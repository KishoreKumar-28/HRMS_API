using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Domain.Context;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.StatusRepo;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Application.Services.UserOnboarding
{
    /// <summary>
    /// Service for validating and expiring offer letters based on their validity period.
    /// </summary>
    public class OfferLetterValidationService : IOfferLetterValidationService
    {
        private readonly HRMSDbContext _context;
        private readonly IStatusRepository _statusRepository;
        private readonly IAuditRepository _auditRepository;

        public OfferLetterValidationService(
            HRMSDbContext context,
            IStatusRepository statusRepository,
            IAuditRepository auditRepository)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _statusRepository = statusRepository ?? throw new ArgumentNullException(nameof(statusRepository));
            _auditRepository = auditRepository ?? throw new ArgumentNullException(nameof(auditRepository));
        }

        /// <inheritdoc />
        public async Task<int> ExpireInvalidOffersAsync(CancellationToken ct = default)
        {
            try
            {
                var today = DateTime.UtcNow.Date;
                AppLogger.Info($"Starting offer letter validation process for date: {today:yyyy-MM-dd}");

                // Get "Expired" status
                var expiredStatus = await _statusRepository.GetStatusByAction(StatusConstants.Expired, ct);
                if (expiredStatus == null)
                {
                    AppLogger.Error("Expired status not found in database. Cannot proceed with offer letter expiration.");
                    return 0;
                }

                // Get "Released" status to identify offers that need checking
                var releasedStatus = await _statusRepository.GetStatusByAction(StatusConstants.Released, ct);
                if (releasedStatus == null)
                {
                    AppLogger.Error("Released status not found in database. Cannot proceed with offer letter expiration.");
                    return 0;
                }

                // Find all active offer letters where:
                // 1. PreofferStatusId is Released (not yet accepted/rejected)
                // 2. OfferDate + OfferValidity <= today (offer has expired on or before today)
                // 3. IsActive = true
                // This will catch all offers that expired today or any time in the past
                var expiredOffers = await _context.PreofferEmployeeDetails
                    .Where(p => 
                        p.IsActive == true &&       
                        (p.PreofferStatusId == releasedStatus.StatusId || p.PreofferStatusId == null) &&
                        p.OfferDate.Date.AddDays(p.OfferValidity) <= today)
                    .ToListAsync(ct);

                if (!expiredOffers.Any())
                {
                    AppLogger.Info("No expired offer letters found.");
                    return 0;
                }

                AppLogger.Info($"Found {expiredOffers.Count} expired offer letter(s) to process.");

                int expiredCount = 0;
                var systemUserId = 1; // System user ID for automated processes

                foreach (var offer in expiredOffers)
                {
                    try
                    {
                        var expiryDate = offer.OfferDate.Date.AddDays(offer.OfferValidity);
                        
                        // Capture old state for audit
                        var oldValue = JsonSerializer.Serialize(new
                        {
                            offer.PreofferEmpDetailId,
                            offer.TempUserId,
                            offer.CandidateName,
                            offer.OfferDate,
                            offer.OfferValidity,
                            PreofferStatusId = offer.PreofferStatusId,
                            IsActive = offer.IsActive
                        });

                        // Update offer status to expired
                        offer.PreofferStatusId = expiredStatus.StatusId;
                        offer.EditedAt = DateTime.UtcNow;
                        offer.EditedBy = systemUserId;

                        _context.PreofferEmployeeDetails.Update(offer);

                        // Create audit log
                        var auditId = await _auditRepository.AddAsync(
                            nameof(PreofferEmployeeDetail),
                            offer.PreofferEmpDetailId.ToString(),
                            oldValue,
                            JsonSerializer.Serialize(new
                            {
                                offer.PreofferEmpDetailId,
                                offer.TempUserId,
                                offer.CandidateName,
                                offer.OfferDate,
                                offer.OfferValidity,
                                PreofferStatusId = offer.PreofferStatusId,
                                IsActive = offer.IsActive
                            }),
                            $"Offer letter automatically expired. Offer valid until: {expiryDate:yyyy-MM-dd}",
                            systemUserId,
                            ct);

                        offer.ReasonId = auditId;
                        _context.PreofferEmployeeDetails.Update(offer);

                        expiredCount++;

                        AppLogger.Info($"Expired offer for TempUserId: {offer.TempUserId}, Candidate: {offer.CandidateName}, " +
                                     $"Offer Date: {offer.OfferDate:yyyy-MM-dd}, Validity: {offer.OfferValidity} days, " +
                                     $"Expired on: {expiryDate:yyyy-MM-dd}");
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error($"Error expiring offer for TempUserId: {offer.TempUserId}, Candidate: {offer.CandidateName}. Error: {ex.Message}", ex);
                        // Continue processing other offers even if one fails
                    }
                }

                // Save all changes
                await _context.SaveChangesAsync(ct);

                AppLogger.Info($"Offer letter validation completed. Total expired: {expiredCount}");
                return expiredCount;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Fatal error in ExpireInvalidOffersAsync: {ex.Message}", ex);
                throw;
            }
        }
    }
}
