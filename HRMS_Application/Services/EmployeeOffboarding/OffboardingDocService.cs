using Azure.Storage.Blobs;
using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Application.Interfaces.FileUploadService;
using HRMS_Application.Interfaces.Template;
using HRMS_Application.Interfaces.TemplateType;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.EmployeeOffboard;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    /// <summary>
    /// Provides document generation capabilities for employee offboarding.
    /// </summary>
    /// <summary>
    /// Provides document generation and upload capabilities for employee offboarding.
    /// </summary>
    public sealed class OffboardingDocService : IOffboardingDocService
    {
        private const string ContainerName = "offboarding";

        private readonly IOffboardingDocRepository _repo;
        private readonly IFileUploadService _fileUploadService;
        private readonly ITemplateService _templateService;
        private readonly ITemplateTypeService _templateTypeService;

        public OffboardingDocService(IOffboardingDocRepository repo, IFileUploadService fileUploadService, ITemplateService templateService, ITemplateTypeService templateTypeService)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _fileUploadService = fileUploadService ?? throw new ArgumentNullException(nameof(fileUploadService));
            _templateService = templateService ?? throw new ArgumentNullException(nameof(templateService));
            _templateTypeService = templateTypeService ?? throw new ArgumentNullException(nameof(templateTypeService));
        }

        /// <inheritdoc />
        public async Task<string> UploadRelievingLetterAsync(long offboardId, string fileBase64, string? fileName, int uploadedBy)
        {
            if (offboardId <= 0)
                throw new ArgumentException("Invalid offboardId.", nameof(offboardId));
            if (uploadedBy <= 0)
                throw new ArgumentException("Invalid uploadedBy.", nameof(uploadedBy));
            if (string.IsNullOrWhiteSpace(fileBase64))
                throw new ArgumentException("fileBase64 is required.", nameof(fileBase64));

            HRMS_Domain.Models.Entity.EmployeeOffboard? offboard = await _repo.GetActiveWithEmployeeAsync(offboardId);

            if (offboard == null)
                throw new KeyNotFoundException("Offboarding record not found.");

            // Only allow uploading relieving letter after exit interview is done or it is a termination
            if (!string.Equals(offboard.OffboardingStatus, OffboardConstants.StateExitInterviewDone, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(offboard.OffboardingStatus, OffboardConstants.StateTerminated, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Offboarding letter can only be uploaded after exit interview is completed or if it is a termination.");

            var pdfBytes = DecodeAndValidatePdfBase64(fileBase64);
            var safeName = ToSafeFileName(offboard.Emp?.UserName ?? offboard.EmpId.ToString());
            var finalFileName = string.IsNullOrWhiteSpace(fileName)
                ? $"RelievingLetter-{safeName}.pdf"
                : EnsurePdfExtension(ToSafeFileName(fileName));

            var base64Clean = Convert.ToBase64String(pdfBytes);
            var url = await _fileUploadService.UploadBase64File(base64Clean, finalFileName, ContainerName);
            if (string.IsNullOrWhiteSpace(url))
                throw new InvalidOperationException("Relieving letter upload failed.");

            await _repo.UpdateRelievingLetterAsync(offboardId, url, uploadedBy, DateTime.UtcNow);

            AppLogger.Info($"Relieving letter uploaded for offboardId={offboardId}");
            return url;
        }

        /// <inheritdoc />
        public async Task<string> GenerateRelievingLetterAsync(long offboardId, int generatedBy)
        {
            return await GenerateRelievingLetterInternalAsync(offboardId, generatedBy, forceRegenerate: false);
        }

        /// <inheritdoc />
        public async Task<string> RegenerateRelievingLetterAsync(long offboardId, int regeneratedBy)
        {
            return await GenerateRelievingLetterInternalAsync(offboardId, regeneratedBy, forceRegenerate: true);
        }

        private async Task<string> GenerateRelievingLetterInternalAsync(long offboardId, int userId, bool forceRegenerate)
        {
            if (offboardId <= 0)
                throw new ArgumentException("Invalid offboardId.", nameof(offboardId));
            if (userId <= 0)
                throw new ArgumentException("Invalid userId.", nameof(userId));

            EmployeeOffboard? offboard = await _repo.GetActiveWithEmployeeAsync(offboardId);

            if (offboard == null)
                throw new KeyNotFoundException("Offboarding record not found.");

            // Only allow generating relieving letter after exit interview is done or it is a termination
            if (!string.Equals(offboard.OffboardingStatus, OffboardConstants.StateExitInterviewDone, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(offboard.OffboardingStatus, OffboardConstants.StateTerminated, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Relieving letter can only be generated after exit interview is completed or if it is a termination.");

            if (!forceRegenerate && !string.IsNullOrWhiteSpace(offboard.RelievingLetterUrl))
                return offboard.RelievingLetterUrl;

            try
            {
                AppLogger.Info($"Fetching relieving letter template for companyId={offboard.CompanyId}");
                // Fetch the template
                var templateType = await _templateTypeService.GetNameAsync(TemplateTypeConstants.Relieving, default);

                var pagedTemplates = await _templateService.PagedListAsync(
                    templateTypeId: templateType.TemplateTypeId,
                    isActive: true,
                    q: null,
                    page: 1,
                    pageSize: 12,
                    isSuperAdmin: false,
                    userCompanyId: offboard.CompanyId ?? Guid.Empty,
                    userBranchId: null,
                    ct: default
                );

                var template = pagedTemplates.Items.FirstOrDefault();
                if (template == null || string.IsNullOrWhiteSpace(template.TemplateUrl))
                {
                    AppLogger.Error($"No active relieving letter template found for companyId={offboard.CompanyId}");
                    throw new InvalidOperationException("No active relieving letter template found.");
                }

                // Gather data for replacement
                var emp = offboard.Emp;
                var exitType = offboard.ExitType;
                var exitReason = offboard.ExitReason;
                string letterDate = DateTime.UtcNow.ToString("dd-MM-yyyy");
                string dor = offboard.ResignationDate.ToString("dd-MM-yyyy");
                string dol = offboard.EmploymentEndDate.ToString("dd-MM-yyyy");
                string doj = emp?.JoiningDate?.ToString("dd-MM-yyyy") ?? string.Empty;
                string name = emp?.UserName ?? offboard.EmpId.ToString();
                string empCode = emp?.EmployeeCode ?? string.Empty;
                string levelName = emp?.Designation?.DesignationName ?? string.Empty;
                string exitReason1 = exitReason?.ExitReasonName ?? string.Empty;

                // Prepare placeholders for docx
                var placeholders = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
                {
                    ["«LetterDate»"] = letterDate,
                    ["«Name»"] = name,
                    ["«EmpId»"] = empCode,
                    ["«LevelName»"] = levelName,
                    ["«GroupDOJ»"] = doj,
                    ["«DOL»"] = dol,
                    ["«Exit_Reason1»"] = exitReason1,
                    ["«DOR»"] = dor
                };

                // Download template docx from blob
                byte[] fileBytes = await GetBlobBytesFromUrlAsync(template.TemplateUrl);

                // Replace placeholders and generate PDF
                var gemBoxWordDocProcessor = new HRMS_Infrastructure.Repository.WordDocProcessor.GemBoxWordDocProcessor();
                var wordEditResult = gemBoxWordDocProcessor.EditAndConvert(fileBytes, placeholders!);
                var pdfBytes = wordEditResult.UpdatedPdf;

                var base64 = Convert.ToBase64String(pdfBytes);
                var safeEmpName = ToSafeFileName(name);
                var fileName = $"RelievingLetter-{safeEmpName}.pdf";

                var url = await _fileUploadService.UploadBase64File(base64, fileName, ContainerName);
                if (string.IsNullOrWhiteSpace(url))
                {
                    AppLogger.Error($"Relieving letter upload failed for offboardId={offboardId}");
                    throw new InvalidOperationException("Relieving letter upload failed.");
                }

                await _repo.UpdateRelievingLetterAsync(offboardId, url, userId, DateTime.UtcNow);

                AppLogger.Info($"Relieving letter {(forceRegenerate ? "regenerated" : "generated")} for offboardId={offboardId}");
                return url;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Failed to generate relieving letter for offboardId={offboardId}. {ex}");
                throw;
            }
        }

        /// <summary>
        /// Normalizes a string for safe use as part of a filename.
        /// </summary>
        /// <param name="value">Raw value.</param>
        /// <returns>Filename-safe value.</returns>
        private static string ToSafeFileName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "Employee";

            var trimmed = value.Trim();
            foreach (var c in Path.GetInvalidFileNameChars())
                trimmed = trimmed.Replace(c, '_');

            trimmed = trimmed.Replace(' ', '_');
            return trimmed.Length > 100 ? trimmed[..100] : trimmed;
        }

        private static string EnsurePdfExtension(string fileName)
        {
            if (fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                return fileName;
            return fileName + ".pdf";
        }

        private static byte[] DecodeAndValidatePdfBase64(string fileBase64)
        {
            string cleaned = fileBase64;
            var commaIndex = cleaned.IndexOf(',');
            if (commaIndex >= 0)
                cleaned = cleaned[(commaIndex + 1)..];

            byte[] bytes;
            try
            {
                bytes = Convert.FromBase64String(cleaned);
            }
            catch
            {
                throw new ArgumentException("Invalid base64 content.", nameof(fileBase64));
            }

            const int maxBytes = 10 * 1024 * 1024; // 10MB
            if (bytes.Length == 0 || bytes.Length > maxBytes)
                throw new ArgumentException("Invalid file size.", nameof(fileBase64));

            // Basic PDF magic header check: %PDF-
            if (bytes.Length < 5 || bytes[0] != 0x25 || bytes[1] != 0x50 || bytes[2] != 0x44 || bytes[3] != 0x46 || bytes[4] != 0x2D)
                throw new ArgumentException("Only PDF files are supported.", nameof(fileBase64));

            return bytes;
        }

        public async Task<byte[]> GetBlobBytesFromUrlAsync(string blobUrl)
        {
            var blobClient = new BlobClient(new Uri(blobUrl));

            using var ms = new MemoryStream();
            await blobClient.DownloadToAsync(ms);
            return ms.ToArray();
        }
    }
}
