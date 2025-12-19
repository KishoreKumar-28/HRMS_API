using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.OnboardingManagement
{
    /// <summary>
    /// Controller for offer letter validation operations.
    /// Provides endpoints to manage automatic expiration of offer letters.
    /// </summary>
    /// <remarks>
    /// This controller is primarily used by background workers but can also be called manually.
    /// </remarks>
    [Authorize]
    [Route("api/offer-letter-validation")]
    [ApiController]
    [Produces("application/json")]
    public class OfferLetterValidationController : ControllerBase
    {
        private readonly IOfferLetterValidationService _offerLetterValidationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="OfferLetterValidationController"/> class.
        /// </summary>
        /// <param name="offerLetterValidationService">The service for offer letter validation operations.</param>
        public OfferLetterValidationController(IOfferLetterValidationService offerLetterValidationService)
        {
            _offerLetterValidationService = offerLetterValidationService ?? throw new ArgumentNullException(nameof(offerLetterValidationService));
        }

        /// <summary>
        /// Expires offer letters that have passed their validity period.
        /// </summary>
        /// <remarks>
        /// This endpoint identifies all active offer letters where:
        /// - OfferDate + OfferValidity &lt; current date
        /// - PreofferStatusId is Released (not yet accepted/rejected)
        /// - IsActive is true
        /// 
        /// The endpoint updates the PreofferStatusId to "Expired" and creates an audit log for each expired offer.
        /// 
        /// This endpoint is typically called by a background worker but can also be triggered manually if needed.
        /// </remarks>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The number of offer letters that were expired</returns>
        /// <response code="200">Returns the count of expired offer letters</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost("expire-invalid-offers")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ExpireInvalidOffersAsync(CancellationToken ct)
        {
            try
            {
                AppLogger.Info("Manual trigger: Expiring invalid offer letters");
                
                var expiredCount = await _offerLetterValidationService.ExpireInvalidOffersAsync(ct);

                return Ok(new
                {
                    success = true,
                    message = $"Successfully expired {expiredCount} offer letter(s)",
                    expiredCount = expiredCount,
                    processedAt = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error expiring invalid offer letters: {ex.Message}", ex);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new
                    {
                        success = false,
                        message = "An error occurred while expiring offer letters",
                        error = ex.Message
                    });
            }
        }
    }
}
