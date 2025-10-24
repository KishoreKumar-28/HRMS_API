using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Domain.Models.Request;
using HRMS_Domain.Models.Result;
using HRMS_Domain.Utilities.Pagination;

namespace HRMS_Application.Interfaces.WFHManagement
{
    public interface IWFHTransactionService
    {
        /// <summary>
        /// Retrieves paged WFH transactions based on the provided query.
        /// </summary>
        /// <param name="wfhHistoryQuery">The query parameters for filtering and pagination.</param>
        /// <returns>A paged result of WFH transactions.</returns>
        Task<PagedResult<WfhTransactionDto>> GetWFHTransactionsAsync(WfhHistoryQuery wfhHistoryQuery);

        /// <summary>
        /// Retrieves a WFH transaction by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the WFH transaction.</param>
        /// <returns>The WFH transaction DTO.</returns>
        Task<WfhTransactionDto> GetWFHTransactionByIdAsync(long id);

        /// <summary>
        /// Creates a new WFH transaction.
        /// </summary>
        /// <param name="wfhTransactionDto">The WFH transaction DTO to create.</param>
        /// <returns>The created WFH transaction DTO.</returns>
        Task<WfhTransactionDto> CreateWFHTransactionAsync(WfhTransactionDto wfhTransactionDto);

        /// <summary>
        /// Updates an existing WFH transaction.
        /// </summary>
        /// <param name="wfhTransactionDto">The WFH transaction DTO to update.</param>
        /// <returns>The updated WFH transaction DTO.</returns>
        Task<WfhTransactionDto> UpdateWFHTransactionAsync(WfhTransactionDto wfhTransactionDto);

        /// <summary>
        /// Deletes a WFH transaction by its unique identifier.
        /// </summary>
        /// <param name="wfhTransactionId">The unique identifier of the WFH transaction to delete.</param>
        /// <param name="deletedBy">The identifier of the user performing the deletion.</param>
        /// <returns>True if the deletion was successful; otherwise, false.</returns>
        Task<bool> DeleteWFHTransactionAsync(long wfhTransactionId, int deletedBy);

        /// <summary>
        /// Retrieves all WFH transactions for a specific employee.
        /// </summary>
        /// <param name="empId">The unique identifier of the employee.</param>
        /// <returns>A collection of WFH transaction DTOs for the specified employee.</returns>
        Task<IEnumerable<WfhTransactionDto>> GetWFHTransactionsByEmployeeIdAsync(long empId);

        /// <summary>
        /// Uploads a WFH document for a specific employee.
        /// <para>
        /// <b>File max size:</b> 2 MB<br/>
        /// <b>Accepted file types:</b> PDF, JPG, JPEG, PNG
        /// </para>
        /// </summary>
        /// <param name="wfhDocument">The document file to upload (PDF, JPG, JPEG, PNG, max 2 MB).</param>
        /// <param name="empId">The unique identifier of the employee for whom the document is uploaded.</param>
        /// <returns>
        /// A <see cref="Task{TResult}"/> representing the asynchronous operation, with a string containing the file path or URL of the uploaded document.
        /// </returns>
        Task<string> UploadWFHDocumentAsync(string wfhDocument, long empId);
    }
}
