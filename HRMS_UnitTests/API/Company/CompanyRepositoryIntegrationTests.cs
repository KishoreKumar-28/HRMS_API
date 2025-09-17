//using FluentAssertions;
//using HRMS_Domain.Context;
//using HRMS_Infrastructure.Repository.CompanyRepo;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Text.Json;
//using System.Threading.Tasks;

//namespace HRMS_UnitTests.API.Company
//{
//    public class CompanyRepositoryIntegrationTests
//    {
//        private readonly HRMSDbContext _dbContext;
//        private readonly CompanyRepository _repo;

//        private static readonly string SolutionRoot =
//            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

//        private static readonly string LogDirectory =
//            Path.Combine(SolutionRoot, "TestLogs", "Company");

//        private static readonly string LogFile =
//            Path.Combine(LogDirectory, "CompanyRepoTestResults.txt");

//        public CompanyRepositoryIntegrationTests()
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
//            _repo = new CompanyRepository(_dbContext);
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
//        [InlineData("IntegrationTestCo1", 4)]
//        public async Task AddCompany_ShouldCreateCompany(string companyName, int userId)
//        {
//            try
//            {
//                await _repo.AddCompany(companyName, userId);

//                var inserted = await _dbContext.Companies
//                    .FirstOrDefaultAsync(c => c.Name == companyName);

//                inserted.Should().NotBeNull();
//                inserted!.CreatedBy.Should().Be(userId);

//                await LogResult(nameof(AddCompany_ShouldCreateCompany), true, new { companyName, userId }, 201);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(AddCompany_ShouldCreateCompany), false, new { companyName, userId }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------- READ ----------
//        [Fact]
//        public async Task GetCompanies_ShouldReturnActiveCompanies()
//        {
//            try
//            {
//                var result = await _repo.GetCompanies();
//                result.Should().NotBeNull().And.OnlyContain(c => c.IsActive ?? false);

//                await LogResult(nameof(GetCompanies_ShouldReturnActiveCompanies), true, new { }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetCompanies_ShouldReturnActiveCompanies), false, new { }, 500, ex.Message);
//                throw;
//            }
//        }

//        [Theory]
//        [InlineData("b875bb95-e2c6-4415-bdd0-da6d8b659193")]
//        public async Task GetCompanies_ById_ShouldReturnCompany(Guid id)
//        {
//            try
//            {
//                var result = await _repo.GetCompanies(id);
//                result.Should().NotBeEmpty();

//                await LogResult(nameof(GetCompanies_ById_ShouldReturnCompany), true, new { id }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetCompanies_ById_ShouldReturnCompany), false, new { id }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------- UPDATE ----------
//        [Theory]
//        [InlineData("b875bb95-e2c6-4415-bdd0-da6d8b659193", "UpdatedCompanyName", 4)]
//        public async Task UpdateCompany_ShouldEditCompany(Guid companyId, string newName, int userId)
//        {
//            var existing = await _dbContext.Companies.FindAsync(companyId);
//            if (existing == null)
//            {
//                await LogResult(nameof(UpdateCompany_ShouldEditCompany), false, new { companyId, newName }, 404, "Company not found");
//                throw new KeyNotFoundException($"Company with ID {companyId} not found");
//            }

//            try
//            {
//                await _repo.UpdateCompany(companyId, newName, userId);

//                var updated = await _dbContext.Companies.FindAsync(companyId);
//                updated!.Name.Should().Be(newName);

//                await LogResult(nameof(UpdateCompany_ShouldEditCompany), true, new { companyId, newName, userId }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(UpdateCompany_ShouldEditCompany), false, new { companyId, newName, userId }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------- DELETE ----------
//        [Theory]
//        [InlineData("b875bb95-e2c6-4415-bdd0-da6d8b659193", 4)]
//        public async Task DeleteCompany_ShouldSoftDelete(Guid companyId, int userId)
//        {
//            var existing = await _dbContext.Companies.FindAsync(companyId);
//            if (existing == null)
//            {
//                await LogResult(nameof(DeleteCompany_ShouldSoftDelete), false, new { companyId, userId }, 404, "Company not found");
//                throw new KeyNotFoundException($"Company with ID {companyId} not found");
//            }

//            try
//            {
//                await _repo.DeleteCompany(companyId, userId);

//                var deleted = await _dbContext.Companies.FindAsync(companyId);
//                deleted!.IsActive.Should().BeFalse();

//                await LogResult(nameof(DeleteCompany_ShouldSoftDelete), true, new { companyId, userId }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(DeleteCompany_ShouldSoftDelete), false, new { companyId, userId }, 500, ex.Message);
//                throw;
//            }
//        }
//    }
//}
