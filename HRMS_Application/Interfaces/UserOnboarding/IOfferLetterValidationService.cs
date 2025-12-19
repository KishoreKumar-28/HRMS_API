using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserOnboarding
{
    /// <summary>
    /// Service interface for offer letter validation and expiration management.
    /// </summary>
    public interface IOfferLetterValidationService
    {
        /// <summary>
        /// Expires offer letters that have passed their validity period.
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Number of offer letters that were expired</returns>
        Task<int> ExpireInvalidOffersAsync(CancellationToken ct = default);
    }
}
