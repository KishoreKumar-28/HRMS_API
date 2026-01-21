namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Data transfer object for exit interview question.
    /// </summary>
    public class ExitInterviewQuestionDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the question.
        /// </summary>
        public short QuestionId { get; set; }

        /// <summary>
        /// Gets or sets the question text.
        /// </summary>
        public string QuestionText { get; set; } = null!;

        /// <summary>
        /// Gets or sets the question type (e.g., Text, Rating, Boolean).
        /// </summary>
        public string QuestionType { get; set; } = null!;

        /// <summary>
        /// Gets or sets whether the question must be answered.
        /// </summary>
        public bool IsRequired { get; set; }

        /// <summary>
        /// Gets or sets the display order for the question.
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets the company identifier (optional).
        /// </summary>
        public Guid? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets whether the question is active.
        /// </summary>
        public bool IsActive { get; set; }
    }
}
