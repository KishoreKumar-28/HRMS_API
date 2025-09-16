//using FluentAssertions;
//using HRMS_Domain.Context;
//using HRMS_Infrastructure.Repository.CompanyBranchRepository;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Text.Json;
//using System.Threading.Tasks;

//namespace HRMS_UnitTests.API.CompanyBranch
//{
//    public class CompanyBranchRepositoryIntegrationTests
//    {
//        private readonly HRMSDbContext _dbContext;
//        private readonly CompanyBranchRepository _repo;

//        private static readonly string SolutionRoot =
//            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

//        private static readonly string LogDirectory =
//            Path.Combine(SolutionRoot, "TestLogs", "CompanyBranch");

//        private static readonly string LogFile =
//            Path.Combine(LogDirectory, "CompanyBranchRepoTestResults.txt");

//        public static IEnumerable<object[]> CreateBranchTestData =>
//   new List<object[]>
//   {
//        new object[]
//        {
//            $"b875bb95-e2c6-4415-bdd0-da6d8b659193",
//            $"IntegrationBranch_{new Random().Next(1000, 9999)}",
//            4
//        }
//   };

//        public CompanyBranchRepositoryIntegrationTests()
//        {
//            var config = new ConfigurationBuilder()
//                .SetBasePath(Directory.GetCurrentDirectory())
//                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
//                .Build();

//            var connectionString = config.GetConnectionString("DefaultConnection");

//            var options = new DbContextOptionsBuilder<HRMSDbContext>()
//                .UseNpgsql(connectionString)
//                .Options;

//            _dbContext = new HRMSDbContext(options);
//            _repo = new CompanyBranchRepository(_dbContext);
//        }

//        private async Task LogResult(string testName, bool passed, object inputData, int httpStatusCode, string? error = null)
//        {
//            Directory.CreateDirectory(LogDirectory);

//            var status = passed ? "PASS" : "FAIL";
//            var entry = $"--------------------------------------------------\n" +
//                        $"Test Method : {testName}\n" +
//                        $"Status      : {status}\n" +
//                        $"Http Code   : {httpStatusCode}\n" +
//                        $"Timestamp   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n" +
//                        $"Input Data  : {JsonSerializer.Serialize(inputData)}\n";
//            if (!passed && !string.IsNullOrEmpty(error))
//                entry += $"Error       : {error}\n";
//            entry += "--------------------------------------------------\n\n";

//            await File.AppendAllTextAsync(LogFile, entry);
//        }

//        // ---------- CREATE ----------
//        [Theory]
//        [MemberData(nameof(CreateBranchTestData))]
//        public async Task AddBranch_ShouldCreateBranch(Guid companyId, string branchName, int userId)
//        {
//            try
//            {
//                await _repo.AddBranch(companyId, branchName, userId);

//                var inserted = await _dbContext.Branches
//                    .FirstOrDefaultAsync(b => b.BranchName == branchName);

//                inserted.Should().NotBeNull();
//                inserted!.CompanyId.Should().Be(companyId);
//                inserted.CreatedBy.Should().Be(userId);

//                await LogResult(nameof(AddBranch_ShouldCreateBranch), true, new { companyId, branchName, userId }, 201);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(AddBranch_ShouldCreateBranch), false, new { companyId, branchName, userId }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------- READ ----------
//        [Fact]
//        public async Task GetBranches_ShouldReturnActiveBranches()
//        {
//            try
//            {
//                var result = await _repo.GetBranches();
//                result.Should().NotBeNull().And.OnlyContain(b => b.IsActive ?? false);

//                await LogResult(nameof(GetBranches_ShouldReturnActiveBranches), true, new { }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetBranches_ShouldReturnActiveBranches), false, new { }, 500, ex.Message);
//                throw;
//            }
//        }

//        [Theory]
//        [InlineData("b875bb95-e2c6-4415-bdd0-da6d8b659193")]
//        public async Task GetBranches_ByCompanyId_ShouldReturnBranches(Guid companyId)
//        {
//            try
//            {
//                var result = await _repo.GetBranches(companyId);
//                result.Should().NotBeEmpty();

//                await LogResult(nameof(GetBranches_ByCompanyId_ShouldReturnBranches), true, new { companyId }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetBranches_ByCompanyId_ShouldReturnBranches), false, new { companyId }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------- UPDATE ----------
//        [Theory]
//        [InlineData((short)1, "b875bb95-e2c6-4415-bdd0-da6d8b659193", "UpdatedBranchName", 4)]
//        public async Task UpdateBranch_ShouldEditBranch(short branchId, Guid companyId, string branchName, int userId)
//        {
//            var existing = await _dbContext.Branches.FindAsync(branchId);
//            if (existing == null)
//            {
//                await LogResult(nameof(UpdateBranch_ShouldEditBranch), false, new { branchId, branchName }, 404, "Branch not found");
//                throw new KeyNotFoundException($"Branch with ID {branchId} not found");
//            }

//            try
//            {
//                await _repo.UpdateBranch(branchId, companyId, branchName, userId);

//                var updated = await _dbContext.Branches.FindAsync(branchId);
//                updated!.BranchName.Should().Be(branchName);

//                await LogResult(nameof(UpdateBranch_ShouldEditBranch), true, new { branchId, companyId, branchName, userId }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(UpdateBranch_ShouldEditBranch), false, new { branchId, companyId, branchName, userId }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------- DELETE ----------
//        [Theory]
//        [InlineData((short)1, 4)]
//        public async Task DeleteBranch_ShouldSoftDelete(short branchId, int userId)
//        {
//            var existing = await _dbContext.Branches.FindAsync(branchId);
//            if (existing == null)
//            {
//                await LogResult(nameof(DeleteBranch_ShouldSoftDelete), false, new { branchId, userId }, 404, "Branch not found");
//                throw new KeyNotFoundException($"Branch with ID {branchId} not found");
//            }

//            try
//            {
//                await _repo.DeleteBranch(branchId, userId);

//                var deleted = await _dbContext.Branches.FindAsync(branchId);
//                deleted!.IsActive.Should().BeFalse();

//                await LogResult(nameof(DeleteBranch_ShouldSoftDelete), true, new { branchId, userId }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(DeleteBranch_ShouldSoftDelete), false, new { branchId, userId }, 500, ex.Message);
//                throw;
//            }
//        }
//    }
//}
