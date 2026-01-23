using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Application.Interfaces.FileUploadService;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Utilities.Logging;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace HRMS_Application.Services.EmployeeOffboarding
{
	/// <summary>
	/// Provides document generation capabilities for employee offboarding.
	/// </summary>
	public sealed class OffboardingDocService : IOffboardingDocService
	{
		private const string ContainerName = "offboarding";

		private readonly HRMSDbContext _context;
		private readonly IFileUploadService _fileUploadService;

		public OffboardingDocService(HRMSDbContext context, IFileUploadService fileUploadService)
		{
			_context = context ?? throw new ArgumentNullException(nameof(context));
			_fileUploadService = fileUploadService ?? throw new ArgumentNullException(nameof(fileUploadService));
		}

		/// <inheritdoc />
		public async Task<string> GenerateRelievingLetterAsync(long offboardId, int generatedBy)
		{
			if (offboardId <= 0)
				throw new ArgumentException("Invalid offboardId.", nameof(offboardId));
			if (generatedBy <= 0)
				throw new ArgumentException("Invalid generatedBy.", nameof(generatedBy));

			var offboard = await _context.EmployeeOffboards
				.AsTracking()
				.Include(o => o.Emp)
				.FirstOrDefaultAsync(o => o.OffboardId == offboardId && o.IsActive);

			if (offboard == null)
				throw new KeyNotFoundException("Offboarding record not found.");

			if (!string.Equals(offboard.OffboardingStatus, OffboardConstants.StateExitInterviewDone, StringComparison.OrdinalIgnoreCase))
				throw new InvalidOperationException("Relieving letter can only be generated after exit interview is completed.");

			if (!string.IsNullOrWhiteSpace(offboard.RelievingLetterUrl))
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

				offboard.RelievingLetterUrl = url;
				offboard.RelievingLetterSentAt = DateTime.UtcNow;
				offboard.RelievingLetterSentBy = generatedBy;
				offboard.EditedBy = generatedBy;
				offboard.UpdatedAt = DateTime.UtcNow;

				await _context.SaveChangesAsync();

				AppLogger.Info($"Relieving letter generated for offboardId={offboardId}");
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
	}
}
