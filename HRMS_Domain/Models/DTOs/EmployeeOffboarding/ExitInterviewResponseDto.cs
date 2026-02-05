using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Data transfer object for an exit interview response.
    /// </summary>
    public class ExitInterviewResponseDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the response.
        /// </summary>
        public long ResponseId { get; set; }

        /// <summary>
        /// Gets or sets the offboard record identifier.
        /// </summary>
		[Range(1, long.MaxValue)]
        public long OffboardId { get; set; }

        /// <summary>
        /// Gets or sets the employee identifier.
        /// </summary>
		[Range(1, int.MaxValue)]
        public int EmpId { get; set; }

        /// <summary>
        /// Gets or sets the question identifier.
        /// </summary>
		[Range(1, short.MaxValue)]
        public short QuestionId { get; set; }

		/// <summary>
		/// Gets or sets the question text (helper field for GET responses).
		/// </summary>
		public string? QuestionText { get; set; }

        /// <summary>
        /// Gets or sets the answer text (when question type is text).
        /// </summary>
		[StringLength(1000)]
        public string? AnswerText { get; set; }

        /// <summary>
        /// Gets or sets the answer rating (when question type is rating).
        /// </summary>
		[Range(1, int.MaxValue)]
        public int? AnswerRating { get; set; }

        /// <summary>
        /// Gets or sets the answer boolean (when question type is boolean).
        /// </summary>
        public bool? AnswerBoolean { get; set; }
    }
}
