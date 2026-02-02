using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Application.Interfaces.FileUploadService;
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

		public OffboardingDocService(IOffboardingDocRepository repo, IFileUploadService fileUploadService)
		{
			_repo = repo ?? throw new ArgumentNullException(nameof(repo));
			_fileUploadService = fileUploadService ?? throw new ArgumentNullException(nameof(fileUploadService));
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

			HRMS_Domain.Models.Entity.EmployeeOffboard? offboard = await _repo.GetActiveWithEmployeeAsync(offboardId);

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
				var empName = offboard.Emp?.UserName ?? offboard.EmpId.ToString();
				var empCode = offboard.Emp?.EmployeeCode;
				var pdfBytes = CreateRelievingLetterPdf(empName, empCode, offboard.EmpId, offboard.EmploymentEndDate);
				var base64 = Convert.ToBase64String(pdfBytes);
				var safeEmpName = ToSafeFileName(empName);
				var fileName = $"RelievingLetter-{safeEmpName}.pdf";

				var url = await _fileUploadService.UploadBase64File(base64, fileName, ContainerName);
				if (string.IsNullOrWhiteSpace(url))
					throw new InvalidOperationException("Relieving letter upload failed.");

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
		/// Creates a relieving letter PDF as a byte array.
		/// </summary>
		/// <param name="employeeName">Employee name to print in the document.</param>
		/// <param name="employeeCode">Employee code to print in the document (preferred).</param>
		/// <param name="empIdFallback">Fallback employee identifier if <paramref name="employeeCode"/> is not available.</param>
		/// <param name="employmentEndDate">The effective employment end date.</param>
		/// <returns>PDF file bytes.</returns>
		private static byte[] CreateRelievingLetterPdf(string employeeName, string? employeeCode, int empIdFallback, DateOnly employmentEndDate)
		{
			var codeText = string.IsNullOrWhiteSpace(employeeCode) ? $"EmpId: {empIdFallback}" : $"EmpCode: {employeeCode}";
			var lines = new[]
			{
				$"This is to certify that {employeeName} ({codeText}) has been relieved from the services of the organization effective {employmentEndDate:yyyy-MM-dd}.",
				string.Empty,
				"Regards,",
				"HR"
			};

			return CreatePdfFromLines("RELIEVING LETTER", lines);
		}

		/// <summary>
		/// Creates a simple PDF document from a title and a set of text lines.
		/// This is intentionally generic so it can be reused once a template engine/source is introduced.
		/// </summary>
		/// <param name="title">Document title.</param>
		/// <param name="lines">Body lines. Use empty strings to insert blank lines.</param>
		/// <returns>PDF file bytes.</returns>
		private static byte[] CreatePdfFromLines(string title, IEnumerable<string> lines)
		{
			using var ms = new MemoryStream();
			using var doc = new Document(PageSize.A4, 50, 50, 50, 50);
			PdfWriter.GetInstance(doc, ms);
			doc.Open();

			var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
			var bodyFont = FontFactory.GetFont(FontFactory.HELVETICA, 11);

			doc.Add(new Paragraph(title, titleFont) { Alignment = Element.ALIGN_CENTER });
			doc.Add(Chunk.NEWLINE);
			doc.Add(Chunk.NEWLINE);

			foreach (var line in lines)
			{
				if (string.IsNullOrEmpty(line))
				{
					doc.Add(Chunk.NEWLINE);
					continue;
				}

				doc.Add(new Paragraph(line, bodyFont));
			}

			doc.Close();
			return ms.ToArray();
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
	}
}
