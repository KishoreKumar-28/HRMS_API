using HRMS_Application.Interfaces.AnnualReview;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.AnnualReview;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.AnnualReview;
using HRMS_Infrastructure.Interfaces.QuarterlyGoalsReviewsRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HRMS_Domain.Utilities.Pagination;
using static HRMS_Domain.Models.DTOs.AnnualReview.TrainingNeedDto;
using HRMS_Infrastructure.Interfaces.UserManagement;

namespace HRMS_Application.Services.AnnualReview
{
    public class AnnualReviewService : IAnnualReviewService
    {
        private readonly IAnnualReviewRepository _repo;
        private readonly IQuarterlyGoalsReviewsRepository _quarterlyRepo;
        private readonly IUserManagement _userRepo;

        public AnnualReviewService(IAnnualReviewRepository repo, IQuarterlyGoalsReviewsRepository quarterlyRepo, IUserManagement userRepo)
        {
            _repo = repo;
            _quarterlyRepo = quarterlyRepo;
            _userRepo = userRepo;
        }

        public async Task<AnnualReviewInitiateResponseDto> InitiateReviewAsync(AnnualReviewInitiateDto dto, int userId, CancellationToken ct)
        {
            var existing = await _repo.GetReviewByQuarterlyIdAsync(dto.QuarterlyReviewId, userId, ct);
            
            if (existing != null)
            {
                return new AnnualReviewInitiateResponseDto
                {
                    AnnualReviewId = existing.AnnualReviewId,
                    Status = existing.Status?.StatusAction ?? "Draft"
                };
            }

            // Get Draft Status
            var draftStatus = await _quarterlyRepo.GetStatusByActionAsync("Draft", ct)
                ?? throw new InvalidOperationException("Draft status not configured.");

            // Initiate new
            var user = await _quarterlyRepo.GetUserWithManagerAsync(userId, ct)
                ?? throw new KeyNotFoundException("User not found.");

            var review = new HRMS_Domain.Models.Entity.AnnualReview
            {
                EmployeeId = userId,
                CompanyId = user.CompanyId,
                FinancialYear = dto.YearRange,
                QuarterlyReviewId = dto.QuarterlyReviewId,
                StatusId = draftStatus.StatusId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            };

            await _repo.AddReviewAsync(review, ct);

            return new AnnualReviewInitiateResponseDto
                {
                    AnnualReviewId = review.AnnualReviewId,
                    Status = "Draft"
                };
        }

        public async Task SaveAttributeResponsesAsync(AttributeResponseSaveDto dto, int userId, CancellationToken ct)
        {
            var responses = dto.Attributes.SelectMany(a => a.Questions.Select(q => new AnnualAttributeResponse
            {
                AnnualReviewId = dto.AnnualReviewId,
                QuestionId = q.QuestionId,
                EmployeeRatingId = q.EmployeeRatingId,
                EmployeeComment = q.EmployeeComments,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            })).ToList();

            await _repo.SaveAttributeResponsesBulkAsync(responses, ct);
        }

        public async Task SaveReflectionAnswersAsync(ReflectionAnswerSaveDto dto, int userId, CancellationToken ct)
        {
            var answers = dto.Answers.Select(a => new AnnualReflectionAnswer
            {
                AnnualReviewId = dto.AnnualReviewId,
                QuestionId = a.QuestionId,
                AnswerText = a.AnswerText,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            }).ToList();

            await _repo.SaveReflectionAnswersBulkAsync(answers, ct);
        }

        public async Task SaveTrainingNeedsAsync(TrainingNeedSaveDto dto, int userId, CancellationToken ct)
        {
            var needs = dto.TrainingPrograms.Select(p => new AnnualTrainingNeed
            {
                AnnualReviewId = dto.AnnualReviewId,
                TrainingProgramId = p.TrainingProgramId,
                Comments = p.Comments,
                EntryByUserId = userId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            }).ToList();

            await _repo.SaveTrainingNeedsBulkAsync(needs, ct);
        }

        public async Task<AnnualReviewDetailsDto> GetReviewDetailsAsync(
    int annualReviewId,
    int userId,
    CancellationToken ct)
        {
            var review = await _repo.GetReviewByIdAsync(annualReviewId, userId, ct)
                ?? throw new KeyNotFoundException("Annual Review not found.");

            var attributes = await _repo.GetAttributeResponsesAsync(annualReviewId, ct);
            var reflections = await _repo.GetReflectionAnswersAsync(annualReviewId, ct);
            var trainingNeeds = await _repo.GetTrainingNeedsAsync(annualReviewId, ct);

            var nineBoxOutcome = await _repo.GetAnnualNineBoxOutcomeAsync(annualReviewId, ct);

            var kraReviewScores = await PopulateQuarterlyScoreHistoryAsync(review.FinancialYear, userId, ct);


            bool employeeAttributeSubmitted =
                attributes.Any(x => x.EmployeeRatingId.HasValue);

            bool managerAttributeSubmitted =
                attributes.Any(x => x.ManagerRatingId.HasValue);

            bool employeeReflectionSubmitted =
                reflections.Any();

            bool employeeTrainingSubmitted =
                trainingNeeds.Any();

            bool employeeOverallCommentSubmitted =
                !string.IsNullOrWhiteSpace(review.EmployeeOverallComment);

            bool managerOverallCommentSubmitted =
                !string.IsNullOrWhiteSpace(review.ManagerOverallComment);

            bool hrOverallCommentSubmitted =
                !string.IsNullOrWhiteSpace(review.HrOverallComment);

            return new AnnualReviewDetailsDto
            {
                AnnualReviewId = review.AnnualReviewId,
                Status = review.Status?.StatusAction ?? "Draft",
                EmployeeName = review.Employee?.UserName,
                ManagerName = review.Manager?.UserName,
                EmployeeOverallComment = review.EmployeeOverallComment,
                ManagerOverallComment = review.ManagerOverallComment,
                HrOverallComment = review.HrOverallComment,
                EmployeeAttributeIsSubmitted = employeeAttributeSubmitted,
                ManagerAttributeIsSubmitted = managerAttributeSubmitted,
                EmployeeReflectionIsSubmitted = employeeReflectionSubmitted,
                EmployeeTrainingNeedIsSubmitted = employeeTrainingSubmitted,
                EmployeeOverallCommentIsSubmitted = employeeOverallCommentSubmitted,
                ManagerOverallCommentIsSubmitted = managerOverallCommentSubmitted,
                HrOverallCommentIsSubmitted = hrOverallCommentSubmitted,
                KraReview = kraReviewScores,
                AnnualNineBox = nineBoxOutcome == null
                ? null
                : new AnnualNineBoxOutCome
                {
                    PerformanceLevel = nineBoxOutcome.PerformanceLevel,
                    PotentialLevel = nineBoxOutcome.PotentialLevel,
                    NineBoxId = nineBoxOutcome.NineBoxId,
                    CategoryName = nineBoxOutcome.CategoryName
                },
                Attributes = attributes
                    .GroupBy(r => new
                    {
                        r.Question.AttributeId,
                        r.Question.Attribute.AttributeName
                    })
                    .Select(g =>
                    {
                        bool employeeSubmitted = g.Any(x => x.EmployeeRatingId.HasValue);
                        bool managerSubmitted = g.Any(x => x.ManagerRatingId.HasValue);

                        return new AttributeGroupGetDto
                        {
                            AttributeId = g.Key.AttributeId,
                            AttributeName = g.Key.AttributeName,
                            EmployeeIsSubmitted = employeeSubmitted,
                            ManagerIsSubmitted = managerSubmitted,

                            EmployeeData = employeeSubmitted
                                ? new AttributeActorDataDto
                                {                                    
                                    Questions = g
                                        .Where(x => x.EmployeeRatingId.HasValue)
                                        .Select(x => new AttributeQuestionDetailDto
                                        {
                                            QuestionId = x.QuestionId,
                                            QuestionText = x.Question.QuestionText,
                                            RatingId = x.EmployeeRatingId,
                                            RatingName = x.EmployeeRating?.RatingName,
                                            Comments = x.EmployeeComment,
                                            CreatedBy = x.CreatedByNavigation.UserName,
                                            CreatedAt = x.CreatedAt
                                        })
                                        .OrderBy(x => x.QuestionId)
                                        .ToList()
                                }
                                : new AttributeActorDataDto(),

                            ManagerData = managerSubmitted
                                ? new AttributeActorDataDto
                                {
                                    Questions = g
                                        .Where(x => x.ManagerRatingId.HasValue)
                                        .Select(x => new AttributeQuestionDetailDto
                                        {
                                            QuestionId = x.QuestionId,
                                            QuestionText = x.Question.QuestionText,
                                            RatingId = x.ManagerRatingId,
                                            RatingName = x.ManagerRating?.RatingName,
                                            Comments = x.ManagerComment,
                                            CreatedBy = x.EditedByNavigation?.UserName,
                                            CreatedAt = x.EditedAt ?? x.CreatedAt
                                        })
                                        .OrderBy(x => x.QuestionId)
                                        .ToList()
                                }
                                : new AttributeActorDataDto() 
                        };
                    })
                    .OrderBy(x => x.AttributeId)
                    .ToList(),

                Reflections = new ReflectionSectionDto
                {
                    IsSubmitted = reflections.Any(),
                    Questions = reflections
                        .Select(r => new ReflectionAnswerDto
                        {
                            QuestionId = r.QuestionId,
                            QuestionText = r.Question.QuestionText,
                            AnswerText = r.AnswerText,
                            CreateBy = r.CreatedByNavigation.UserName,
                            CreateAt = r.CreatedAt
                        })
                        .OrderBy(x => x.QuestionId)
                        .ToList()
                },

                TrainingNeeds = new TrainingSectionDto
                {
                    IsSubmitted = trainingNeeds.Any(),
                    Programs = trainingNeeds
                        .Select(n => new TrainingNeedDto
                        {
                            TrainingProgramId = n.TrainingProgramId,
                            ProgramName = n.TrainingProgram?.ProgramName ?? string.Empty,
                            Comments = n.Comments,
                            CreatedBy = n.CreatedByNavigation.UserName,
                            CreatedAt = n.CreatedAt
                        })
                        .OrderBy(x => x.ProgramName)
                        .ToList()
                }
            };
        }


        public async Task SubmitReviewAsync(AnnualReviewSubmitDto dto, int userId, CancellationToken ct)
        {
            var review = await _repo.GetReviewByIdAsync(dto.AnnualReviewId, userId, ct)
                ?? throw new KeyNotFoundException("Annual Review not found.");

            // 1. Validate Attributes Completion
            if (!await _repo.IsAllAttributesRatedAsync(dto.AnnualReviewId, userId, ct))
                throw new InvalidOperationException("Please complete all Attribute ratings before submitting.");

            // 2. Validate Reflections Completion
            if (!await _repo.IsAllReflectionsAnsweredAsync(dto.AnnualReviewId, userId, ct))
                throw new InvalidOperationException("Please answer all Reflection questions before submitting.");

            // 3. Validate Training Needs (At least section visited/saved)
            var trainingNeeds = await _repo.GetTrainingNeedsAsync(dto.AnnualReviewId, ct);
            if (!trainingNeeds.Any())
                throw new InvalidOperationException("Please select at least one Training Need or confirm the section before submitting.");

            var pendingManagerStatus = await _quarterlyRepo.GetStatusByActionAsync(TableConstants.PendingWithManager, ct)
                ?? throw new InvalidOperationException("Pending with Manager status not configured.");

            review.EmployeeOverallComment = dto.OverallComments;
            review.StatusId = pendingManagerStatus.StatusId;
            review.EditedAt = DateTime.UtcNow;
            review.EditedBy = userId;

            await _repo.UpdateReviewAsync(review, ct);
        }

        private async Task<List<QuarterlyScoreGetDto>> PopulateQuarterlyScoreHistoryAsync(string yearRange, int userId, CancellationToken ct)
        {
            // The repository method already filters Quarters, Goals, and Reviews by the User's ACTIVE CycleId.
            var data = await _quarterlyRepo.GetCurrentYearGoalsAndReviewsAsync(userId, ct);
            var result = new List<QuarterlyScoreGetDto>();

            // We iterate through the quarters of the cycle
            foreach (var quarter in data.Quarters.OrderBy(q => q.Qid))
            {
                // We find the review for this specific quarter in the cycle
                var qReview = data.Reviews.FirstOrDefault(r => r.Qid == quarter.Qid);
                if (qReview == null) continue;

                var empScore = await _quarterlyRepo.GetScoreAsync(qReview.ReviewId, userId, TableConstants.Workforce, ct);
                var mgrScore = await _quarterlyRepo.GetScoreAsync(qReview.ReviewId, userId, TableConstants.ReportingManager, ct);

                var empRating = empScore.HasValue ? await _quarterlyRepo.GetRatingDefinitionByScoreAsync(empScore.Value, ct) : null;
                var mgrRating = mgrScore.HasValue ? await _quarterlyRepo.GetRatingDefinitionByScoreAsync(mgrScore.Value, ct) : null;

                var outcome = await _quarterlyRepo.GetActiveOutcomeAsync(qReview.ReviewId, userId, ct);

                result.Add(new QuarterlyScoreGetDto
                {
                    QuarterlyReviewId = qReview.ReviewId,
                    QuarterTitle = quarter.Title ?? $"Q{quarter.Qid}",
                    YearRange = qReview.YearRange, // Display the actual label stored in the review
                    Employee = new ActorScoreDto { Score = empScore, Rating = empRating?.RatingName },
                    Manager = new ActorScoreDto { Score = mgrScore, Rating = mgrRating?.RatingName },
                    NineBox = outcome == null ? null : new NineBoxSummaryDto
                    {
                        PerformanceScore = outcome.PerformanceScore,
                        PerformanceLevel = outcome.PerformanceLevel,
                        PotentialLevel = outcome.PotentialLevel,
                        NineBoxId = outcome.NineBoxId,
                        CategoryName = outcome.CategoryName
                    }
                });
            }

            return result;
        }

        public async Task<PagedResult<ManagerAnnualReviewEmployeeGetDto>>
   GetManagerEmployeesForReviewAsync(
       int managerId,
       int quarterlyReviewId,
       int? userId,
       string? search,
       int pageNumber,
       int pageSize,
       CancellationToken ct)
        {
            var (employees, totalCount) =
                await _repo.GetManagerEmployeesForAnnualReviewAsync(
                    managerId,
                    quarterlyReviewId,
                    userId,
                    search,
                    pageNumber,
                    pageSize,
                    ct);

            var items = employees.Select(emp =>
            {
                var empAnnualReview = emp.AnnualReviewEmployees
                    .FirstOrDefault(ar =>
                        ar.IsActive == true &&
                        ar.QuarterlyReviewId == quarterlyReviewId);

                string status = "Not Started";
                DateTime? submittedAt = null;   

                if (empAnnualReview != null)
                {
                    submittedAt = empAnnualReview.EditedAt;

                    status = empAnnualReview.Status?.StatusAction switch
                    {
                        TableConstants.Draft => "Draft",
                        TableConstants.PendingWithManager => "Pending with Manager",
                        TableConstants.PendingHrManager => "Submitted to HR",
                        _ => empAnnualReview.Status?.StatusAction ?? "In Progress"
                    };
                }

                return new ManagerAnnualReviewEmployeeGetDto
                {
                    AnnualReviewId = empAnnualReview?.AnnualReviewId, 
                    EmployeeId = emp.UserId,
                    EmployeeName = emp.UserName,
                    Department = emp.Department?.DepartmentName ?? "N/A",
                    Designation = emp.Designation?.DesignationName ?? "N/A",
                    Status = status,
                    SubmittedAt = submittedAt
                };
            }).ToList();

            return new PagedResult<ManagerAnnualReviewEmployeeGetDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNo = pageNumber,
                PageSize = pageSize
            };
        }


        public async Task<AnnualReviewDetailsDto> GetEmployeeReviewDetailForManagerAsync(int annualReviewId, int managerId, int userId, CancellationToken ct)
        {
            // Verify context via the AnnualReviewId passed (which might be the specific employee's review ID from the list)
            var review = await _repo.GetReviewByIdAsync(annualReviewId, userId, ct)
                ?? throw new KeyNotFoundException("Annual Review not found.");

            if (review.Employee.ReportingTo != managerId)
                throw new UnauthorizedAccessException("You are not authorized to view this appraisal.");

            return await GetReviewDetailsAsync(annualReviewId, review.EmployeeId, ct);
        }

        public async Task SaveManagerAttributeReviewAsync(ManagerAttributeSaveDto dto, int managerId, CancellationToken ct)
        {
            var review = await _repo.GetReviewForManagerAsync(dto.AnnualReviewId, ct)
                ?? throw new KeyNotFoundException("Annual Review not found.");

            if (review.Employee.ReportingTo != managerId)
                throw new UnauthorizedAccessException("You are not authorized to review this employee.");

            var responses = dto.Attributes.Select(a => new AnnualAttributeResponse
            {
                AnnualReviewId = dto.AnnualReviewId,
                QuestionId = a.QuestionId,
                ManagerRatingId = a.RatingId,
                ManagerComment = a.Comments,
                EditedBy = managerId,
                EditedAt = DateTime.UtcNow,
                IsActive = true
            }).ToList();

            await _repo.SaveManagerAttributeResponsesBulkAsync(responses, ct);
        }

        public async Task SubmitManagerReviewFinalAsync(ManagerFinalSubmitDto dto, int managerId, CancellationToken ct)
        {
            var review = await _repo.GetReviewForManagerAsync(dto.AnnualReviewId, ct)
                ?? throw new KeyNotFoundException("Annual Review not found.");

            if (review.Employee.ReportingTo != managerId)
                throw new UnauthorizedAccessException("You are not authorized to sign-off this appraisal.");

            // 1. Save manual Nine-Box outcome
            var nineBoxMaster = await _quarterlyRepo.GetNineBoxCategoryAsync(dto.PerformanceLevel, dto.PotentialLevel, ct)
                ?? throw new InvalidOperationException("Nine-Box category mapping not found.");

            var outcome = new AnnualReviewNineBoxOutcome
            {
                AnnualReviewId = dto.AnnualReviewId,
                EmployeeId = review.EmployeeId,
                ManagerId = managerId,
                PerformanceLevel = dto.PerformanceLevel,
                PotentialLevel = dto.PotentialLevel,
                NineBoxId = nineBoxMaster.NineBoxId,
                CategoryName = nineBoxMaster.CategoryName,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = managerId,
                IsActive = true
            };

            await _repo.SaveManualNineBoxOutcomeAsync(outcome, ct);

            // 2. Finalize review status and comment
            var hrStatus = await _quarterlyRepo.GetStatusByActionAsync(TableConstants.PendingHrManager, ct)
                ?? throw new InvalidOperationException("Pending HR Manager status not configured.");

            review.ManagerOverallComment = dto.OverallComment;
            review.StatusId = hrStatus.StatusId;
            review.ManagerId = managerId;
            review.EditedBy = managerId;
            review.EditedAt = DateTime.UtcNow;

            await _repo.UpdateReviewAsync(review, ct);
        }

        public async Task<AnnualReviewDetailsDto>
GetEmployeeAnnualReviewDetailForHrAsync(
    int annualReviewId,
    int userId,
    int hrUserId,
    Guid companyId,
    CancellationToken ct)
        {
            var hrId = await _userRepo.GetByIdAsync(hrUserId, ct);

            if (hrId == null)
                throw new UnauthorizedAccessException("Invalid HR user.");

            var review = await _repo.GetAnnualReviewForHrAsync(
                annualReviewId, userId, companyId, ct)
                ?? throw new KeyNotFoundException("Annual Review not found.");

            return await GetReviewDetailsAsync(
                review.AnnualReviewId,
                userId,
                ct);
        }

    }
}
