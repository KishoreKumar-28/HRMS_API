using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.DTOs.AnnualReview
{
    public class AnnualReviewInitiateDto
    {
        public int QuarterlyReviewId { get; set; }
        public string YearRange { get; set; } = string.Empty;
    }

    public class AnnualReviewInitiateResponseDto
    {
        public int AnnualReviewId { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class AttributeResponseSaveDto
    {
        public int AnnualReviewId { get; set; }
        public List<AttributeGroupDto> Attributes { get; set; } = new();
    }

    public class AttributeGroupDto
    {
        public int AttributeId { get; set; }
        public List<AttributeRatingDto> Questions { get; set; } = new();
    }

    public class AttributeRatingDto
    {
        public int QuestionId { get; set; }
        public short EmployeeRatingId { get; set; }
        public string? EmployeeComments { get; set; }
    }

    public class AttributeGroupGetDto
    {
        public int AttributeId { get; set; }
        public string? AttributeName { get; set; }
        public bool EmployeeIsSubmitted { get; set; }
        public bool ManagerIsSubmitted { get; set; }
        public AttributeActorDataDto EmployeeData { get; set; } = new();
        public AttributeActorDataDto ManagerData { get; set; } = new();
    }

    public class AttributeActorDataDto
    {
        public List<AttributeQuestionDetailDto> Questions { get; set; } = new();
    }

    public class AttributeQuestionDetailDto
    {
        public int QuestionId { get; set; }
        public string? QuestionText { get; set; }
        public short? RatingId { get; set; }
        public string? RatingName { get; set; }
        public string? Comments { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ReflectionAnswerSaveDto
    {
        public int AnnualReviewId { get; set; }
        public List<ReflectionAnswerDto> Answers { get; set; } = new();
    }

    public class ReflectionAnswerDto
    {
        public int QuestionId { get; set; }
        public string? QuestionText { get; set; }
        public string AnswerText { get; set; } = string.Empty;
        public string? CreateBy { get; set; }
        public DateTime CreateAt { get; set; }
    }

    public class TrainingNeedSaveDto
    {
        public int AnnualReviewId { get; set; }
        public List<TrainingNeedItemDto> TrainingPrograms { get; set; } = new();
    }

    public class TrainingNeedItemDto
    {
        public int TrainingProgramId { get; set; }
        public string? Comments { get; set; }
    }

    public class AnnualReviewSubmitDto
    {
        public int AnnualReviewId { get; set; }
        public string OverallComments { get; set; } = string.Empty;
    }

    public class ReflectionSectionDto
    {
        public bool IsSubmitted { get; set; }
        public List<ReflectionAnswerDto> Questions { get; set; } = new();
    }

    public class TrainingSectionDto
    {
        public bool IsSubmitted { get; set; }
        public List<TrainingNeedDto> Programs { get; set; } = new();
    }

    public class AnnualReviewDetailsDto
    {
        public int AnnualReviewId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? EmployeeName { get; set; }
        public string? ManagerName { get; set; }
        public string? EmployeeOverallComment { get; set; }
        public string? ManagerOverallComment { get; set; }
        public string? HrOverallComment { get; set; }
        public bool EmployeeAttributeIsSubmitted { get; set; }
        public bool ManagerAttributeIsSubmitted { get; set; }
        public bool EmployeeReflectionIsSubmitted { get; set; }
        public bool EmployeeTrainingNeedIsSubmitted { get; set; }
        public bool EmployeeOverallCommentIsSubmitted { get; set; }
        public bool ManagerOverallCommentIsSubmitted { get; set; }
        public bool HrOverallCommentIsSubmitted { get; set; }
        public List<QuarterlyScoreGetDto> KraReview { get; set; } = new();
        public List<AttributeGroupGetDto> Attributes { get; set; } = new();
        public ReflectionSectionDto Reflections { get; set; } = new();
        public TrainingSectionDto TrainingNeeds { get; set; } = new();
        public AnnualNineBoxOutCome? AnnualNineBox { get; set; }
    }

    public class QuarterlyScoreGetDto
    {
        public int QuarterlyReviewId { get; set; }
        public string QuarterTitle { get; set; } = string.Empty;
        public string YearRange { get; set; } = string.Empty;
        public ActorScoreDto Employee { get; set; } = new();
        public ActorScoreDto Manager { get; set; } = new();
        public NineBoxSummaryDto? NineBox { get; set; }
    }

    public class ActorScoreDto
    {
        public decimal? Score { get; set; }
        public string? Rating { get; set; }
    }

    public class NineBoxSummaryDto
    {
        public decimal PerformanceScore { get; set; }
        public short PerformanceLevel { get; set; }
        public short PotentialLevel { get; set; }
        public int NineBoxId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }

    public class AnnualNineBoxOutCome
    {
        public short PerformanceLevel { get; set; }
        public short PotentialLevel { get; set; }
        public int NineBoxId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }

    public class TrainingNeedDto
    {
        public int TrainingProgramId { get; set; }
        public string ProgramName { get; set; } = string.Empty;
        public string? Comments { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }        
    }
    public class ManagerAnnualReviewEmployeeGetDto
    {
        public int? AnnualReviewId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? SubmittedAt { get; set; }
    }

    public class ManagerAttributeSaveDto
    {
        public int AnnualReviewId { get; set; }
        public List<ManagerAttributeReviewDto> Attributes { get; set; } = new();
    }

    public class ManagerAttributeReviewDto
    {
        public int QuestionId { get; set; }
        public short RatingId { get; set; }
        public string? Comments { get; set; }
    }

    public class ManagerFinalSubmitDto
    {
        public int AnnualReviewId { get; set; }
        public short PerformanceLevel { get; set; }
        public short PotentialLevel { get; set; }
        public string? OverallComment { get; set; }
    }
}
