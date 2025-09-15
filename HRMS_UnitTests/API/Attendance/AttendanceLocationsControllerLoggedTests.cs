/*using FluentAssertions;
using HRMS_API.Controllers.Attendance;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Repository.Attendance;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using System.Security.Claims;

namespace HRMS_UnitTests.API.Attendance
{
    public class AttendanceLocationsControllerLoggedTests
    {
        private readonly Mock<IAttendanceLocationService> _mockService;
        private readonly AttendanceLocationsController _controller;
        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "AttendanceLocation");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "AttendanceLocationEndpointTestResults.txt");

        public AttendanceLocationsControllerLoggedTests()
        {
            _mockService = new Mock<IAttendanceLocationService>();

            var httpContextAccessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext() };
            httpContextAccessor.HttpContext.User = new ClaimsPrincipal(
                new ClaimsIdentity(new[] { new Claim("uid", "10") }, "mock"));

            var currentUser = new CurrentUserAccessor(httpContextAccessor);
            _controller = new AttendanceLocationsController(_mockService.Object, currentUser);
        }

        private async Task LogResult(
            string testName,
            bool passed,
            object inputData,
            string? errorMessage = null)
        {
            Directory.CreateDirectory(LogDirectory);

            var status = passed ? "PASS" : "FAIL";

            var logEntry = new System.Text.StringBuilder();
            logEntry.AppendLine("--------------------------------------------------");
            logEntry.AppendLine($"Test Method : {testName}");
            logEntry.AppendLine($"Status      : {status}");
            logEntry.AppendLine($"Timestamp   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            logEntry.AppendLine($"Input Data  : {System.Text.Json.JsonSerializer.Serialize(inputData)}");

            if (!passed && !string.IsNullOrEmpty(errorMessage))
            {
                logEntry.AppendLine($"Error       : {errorMessage}");
            }

            logEntry.AppendLine("--------------------------------------------------");
            logEntry.AppendLine();

            await File.AppendAllTextAsync(LogFile, logEntry.ToString());
        }

        // ---------------- GET/LIST ----------------
        [Theory]
        [InlineData(1, "LocationA")]
        [InlineData(null, "LocationB")]
        public async Task GetOrList_ShouldReturnOk(int? id, string expectedName)
        {
            try
            {
                if (id.HasValue && id.Value > 0)
                {
                    var dto = new LocationOutDto(id.Value, expectedName, 12.34m, 56.78m, 100, true, true);
                    _mockService.Setup(s => s.GetAsync(id.Value, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(dto);

                    var result = await _controller.GetOrList(id, null, null, CancellationToken.None);

                    var ok = result.Should().BeOfType<OkObjectResult>().Subject;
                    var value = ok.Value.Should().BeAssignableTo<LocationOutDto>().Subject;
                    value.LocationName.Should().Be(expectedName);

                    await LogResult(nameof(GetOrList_ShouldReturnOk), true, new { id, expectedName });
                }
                else
                {
                    var list = new List<LocationOutDto>
                    {
                        new LocationOutDto(2, expectedName, 12.34m, 56.78m, 100, true, true)
                    };
                    _mockService.Setup(s => s.ListAsync(null, null, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(list);

                    var result = await _controller.GetOrList(null, null, null, CancellationToken.None);

                    var ok = result.Should().BeOfType<OkObjectResult>().Subject;
                    var value = ok.Value.Should().BeAssignableTo<IReadOnlyList<LocationOutDto>>().Subject;
                    value.Should().ContainSingle(x => x.LocationName == expectedName);

                    await LogResult(nameof(GetOrList_ShouldReturnOk), true, new { id, expectedName });
                }
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetOrList_ShouldReturnOk), false, new { id, expectedName }, ex.Message);
                throw;
            }
        }

        [Fact]
        public async Task GetOrList_ShouldReturnNotFound_WhenIdNotExists()
        {
            int id = 999;
            try
            {
                _mockService.Setup(s => s.GetAsync(id, It.IsAny<CancellationToken>()))
                    .ReturnsAsync((LocationOutDto?)null);

                var result = await _controller.GetOrList(id, null, null, CancellationToken.None);

                result.Should().BeOfType<NotFoundResult>();

                await LogResult(nameof(GetOrList_ShouldReturnNotFound_WhenIdNotExists), true, new { id });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetOrList_ShouldReturnNotFound_WhenIdNotExists), false, new { id }, ex.Message);
                throw;
            }
        }

        // ---------------- CREATE ----------------
        [Fact]
        public async Task Create_ShouldReturnOk()
        {
            var dto = new LocationCreateDto("HQ", 12.34m, 56.78m, 100, true, true);
            var outDto = new LocationOutDto(1, "HQ", 12.34m, 56.78m, 100, true, true);

            try
            {
                _mockService.Setup(s => s.CreateAsync(dto, 10, It.IsAny<string>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(outDto);

                var result = await _controller.Create(dto, CancellationToken.None);

                var ok = result.Should().BeOfType<OkObjectResult>().Subject;
                var value = ok.Value.Should().BeAssignableTo<LocationOutDto>().Subject;
                value.LocationName.Should().Be("HQ");

                await LogResult(nameof(Create_ShouldReturnOk), true, new { dto });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Create_ShouldReturnOk), false, new { dto }, ex.Message);
                throw;
            }
        }

        [Fact]
        public async Task Create_ShouldThrow_WhenDtoIsNull()
        {
            try
            {
                Func<Task> act = async () => await _controller.Create(null!, CancellationToken.None);

                await act.Should().ThrowAsync<ArgumentNullException>();

                await LogResult(nameof(Create_ShouldThrow_WhenDtoIsNull), true, new { dto = (object?)null });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Create_ShouldThrow_WhenDtoIsNull), false, new { dto = (object?)null }, ex.Message);
                throw;
            }
        }

        // ---------------- UPDATE ----------------
        [Fact]
        public async Task Update_ShouldReturnOk()
        {
            int id = 1;
            var dto = new LocationUpdateDto("Updated", 11.11m, 22.22m, 200, false, false);
            var outDto = new LocationOutDto(id, "Updated", 11.11m, 22.22m, 200, false, false);
            string reason = "Update location";

            try
            {
                _mockService.Setup(s => s.UpdateAsync(id, dto, 10, reason, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(outDto);

                var result = await _controller.Update(id, dto, reason, CancellationToken.None);

                var ok = result.Should().BeOfType<OkObjectResult>().Subject;
                var value = ok.Value.Should().BeAssignableTo<LocationOutDto>().Subject;
                value.LocationName.Should().Be("Updated");

                await LogResult(nameof(Update_ShouldReturnOk), true, new { id, dto, reason });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Update_ShouldReturnOk), false, new { id, dto, reason }, ex.Message);
                throw;
            }
        }

        [Fact]
        public async Task Update_ShouldReturnBadRequest_WhenIdInvalid()
        {
            int id = 0;
            var dto = new LocationUpdateDto("Name", 1, 1, 1, false, true);
            string reason = "reason";
            try
            {
                var result = await _controller.Update(id, dto, reason, CancellationToken.None);

                var bad = result.Should().BeOfType<BadRequestObjectResult>().Subject;
                bad.Value.Should().Be("id must be greater than zero.");

                await LogResult(nameof(Update_ShouldReturnBadRequest_WhenIdInvalid), true, new { id, dto, reason });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Update_ShouldReturnBadRequest_WhenIdInvalid), false, new { id, dto, reason }, ex.Message);
                throw;
            }
        }

        [Fact]
        public async Task Update_ShouldThrow_WhenReasonMissing()
        {
            int id = 1;
            var dto = new LocationUpdateDto("Name", 1, 1, 1, false, true);
            string? reason = null;
            try
            {
                Func<Task> act = async () => await _controller.Update(id, dto, reason, CancellationToken.None);

                await act.Should().ThrowAsync<ArgumentException>()
                    .WithMessage("*X-Reason header is required*");

                await LogResult(nameof(Update_ShouldThrow_WhenReasonMissing), true, new { id, dto, reason });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Update_ShouldThrow_WhenReasonMissing), false, new { id, dto, reason }, ex.Message);
                throw;
            }
        }

        // ---------------- ACTIVATE ----------------
        [Fact]
        public async Task Activate_ShouldReturnNoContent()
        {
            int id = 1;
            bool active = true;
            string reason = "activate";
            try
            {
                _mockService.Setup(s => s.ActivateAsync(id, active, 10, reason, It.IsAny<CancellationToken>()))
                    .Returns(Task.CompletedTask);

                var result = await _controller.Activate(id, active, reason, CancellationToken.None);

                result.Should().BeOfType<NoContentResult>();

                await LogResult(nameof(Activate_ShouldReturnNoContent), true, new { id, active, reason });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Activate_ShouldReturnNoContent), false, new { id, active, reason }, ex.Message);
                throw;
            }
        }

        [Fact]
        public async Task Activate_ShouldReturnBadRequest_WhenIdInvalid()
        {
            int id = 0;
            bool active = true;
            string reason = "activate";
            try
            {
                var result = await _controller.Activate(id, active, reason, CancellationToken.None);

                var bad = result.Should().BeOfType<BadRequestObjectResult>().Subject;
                bad.Value.Should().Be("id must be greater than zero.");

                await LogResult(nameof(Activate_ShouldReturnBadRequest_WhenIdInvalid), true, new { id, active, reason });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Activate_ShouldReturnBadRequest_WhenIdInvalid), false, new { id, active, reason }, ex.Message);
                throw;
            }
        }

        [Fact]
        public async Task Activate_ShouldThrow_WhenReasonMissing()
        {
            int id = 1;
            bool active = true;
            string? reason = null;
            try
            {
                Func<Task> act = async () => await _controller.Activate(id, active, reason, CancellationToken.None);

                await act.Should().ThrowAsync<ArgumentException>()
                    .WithMessage("*X-Reason header is required*");

                await LogResult(nameof(Activate_ShouldThrow_WhenReasonMissing), true, new { id, active, reason });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Activate_ShouldThrow_WhenReasonMissing), false, new { id, active, reason }, ex.Message);
                throw;
            }
        }

        // ---------------- DELETE ----------------
        [Fact]
        public async Task Delete_ShouldReturnNoContent()
        {
            int id = 1;
            string reason = "delete";
            try
            {
                _mockService.Setup(s => s.DeleteAsync(id, 10, reason, It.IsAny<CancellationToken>()))
                    .Returns(Task.CompletedTask);

                var result = await _controller.Delete(id, reason, CancellationToken.None);

                result.Should().BeOfType<NoContentResult>();

                await LogResult(nameof(Delete_ShouldReturnNoContent), true, new { id, reason });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Delete_ShouldReturnNoContent), false, new { id, reason }, ex.Message);
                throw;
            }
        }

        [Fact]
        public async Task Delete_ShouldReturnBadRequest_WhenIdInvalid()
        {
            int id = 0;
            string reason = "delete";
            try
            {
                var result = await _controller.Delete(id, reason, CancellationToken.None);

                var bad = result.Should().BeOfType<BadRequestObjectResult>().Subject;
                bad.Value.Should().Be("id must be greater than zero.");

                await LogResult(nameof(Delete_ShouldReturnBadRequest_WhenIdInvalid), true, new { id, reason });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Delete_ShouldReturnBadRequest_WhenIdInvalid), false, new { id, reason }, ex.Message);
                throw;
            }
        }

        [Fact]
        public async Task Delete_ShouldThrow_WhenReasonMissing()
        {
            int id = 1;
            string? reason = null;
            try
            {
                Func<Task> act = async () => await _controller.Delete(id, reason, CancellationToken.None);

                await act.Should().ThrowAsync<ArgumentException>()
                    .WithMessage("*X-Reason header is required*");

                await LogResult(nameof(Delete_ShouldThrow_WhenReasonMissing), true, new { id, reason });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Delete_ShouldThrow_WhenReasonMissing), false, new { id, reason }, ex.Message);
                throw;
            }
        }
    }
    public class AttendanceLocationRepoIntegrationTests
    {
        private readonly HRMSDbContext _dbContext;
        private readonly AttendanceLocationRepository _repo;

        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "AttendanceLocation");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "AttendanceLocationRepoTestResults.txt");

        public AttendanceLocationRepoIntegrationTests()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var connectionString = config.GetConnectionString("DefaultConnection");

            var options = new DbContextOptionsBuilder<HRMSDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            _dbContext = new HRMSDbContext(options);

            // Mock IReasonRepository for integration test
            var reasonRepo = new Mock<IAuditRepository>().Object;
            _repo = new AttendanceLocationRepository(_dbContext, reasonRepo);
        }

        private async Task LogResult(string testName, bool passed, object inputData, int httpStatusCode, string? errorMessage = null)
        {
            Directory.CreateDirectory(LogDirectory);

            var status = passed ? "PASS" : "FAIL";
            var logEntry = new System.Text.StringBuilder();
            logEntry.AppendLine("--------------------------------------------------");
            logEntry.AppendLine($"Test Method : {testName}");
            logEntry.AppendLine($"Status      : {status}");
            logEntry.AppendLine($"Http Code   : {httpStatusCode}");
            logEntry.AppendLine($"Timestamp   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            logEntry.AppendLine($"Input Data  : {System.Text.Json.JsonSerializer.Serialize(inputData)}");
            if (!passed && !string.IsNullOrEmpty(errorMessage))
                logEntry.AppendLine($"Error       : {errorMessage}");
            logEntry.AppendLine("--------------------------------------------------");
            logEntry.AppendLine();

            await File.AppendAllTextAsync(LogFile, logEntry.ToString());
        }

        // ---------------- CREATE ----------------
        [Fact]
        public async Task CreateLocation_ShouldStoreInDb()
        {
            var dto = new LocationCreateDto("TestLocation", 10.1m, 20.2m, 50, true, true);
            try
            {
                var result = await _repo.CreateAsync(dto, createdBy: 1, reasonText: "IntegrationTest", CancellationToken.None);
                result.Should().NotBeNull();
                result.LocationName.Should().Be("TestLocation");

                var inserted = await _dbContext.AttendanceLocations.FirstOrDefaultAsync(l => l.LocationName == "TestLocation");
                inserted.Should().NotBeNull();

                await LogResult(nameof(CreateLocation_ShouldStoreInDb), true, dto, 201);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(CreateLocation_ShouldStoreInDb), false, dto, 500, ex.Message);
                throw;
            }
        }

        // ---------------- GET BY ID ----------------
        [Fact]
        public async Task GetLocationById_ShouldReturnLocation()
        {
            // Arrange: Insert a location first
            var location = new AttendanceLocation
            {
                LocationName = "GetByIdTest",
                Latitude = 1,
                Longitude = 2,
                RadiusMeters = 10,
                IsActive = true,
                CreatedBy = 1,
                CreatedAt = DateTime.UtcNow
            };
            _dbContext.AttendanceLocations.Add(location);
            await _dbContext.SaveChangesAsync();

            try
            {
                var result = await _repo.GetAsync(location.LocationId, CancellationToken.None);
                result.Should().NotBeNull();
                result!.LocationName.Should().Be("GetByIdTest");

                await LogResult(nameof(GetLocationById_ShouldReturnLocation), true, new { locationId = location.LocationId }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetLocationById_ShouldReturnLocation), false, new { locationId = location.LocationId }, 500, ex.Message);
                throw;
            }
        }

        [Fact]
        public async Task GetLocationById_ShouldReturnNull_WhenNotExists()
        {
            int nonExistentId = 999999;
            try
            {
                var result = await _repo.GetAsync(nonExistentId, CancellationToken.None);
                result.Should().BeNull();

                await LogResult(nameof(GetLocationById_ShouldReturnNull_WhenNotExists), true, new { locationId = nonExistentId }, 404);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetLocationById_ShouldReturnNull_WhenNotExists), false, new { locationId = nonExistentId }, 500, ex.Message);
                throw;
            }
        }

        // ---------------- LIST ----------------
        [Fact]
        public async Task ListLocations_ShouldReturnAll()
        {
            try
            {
                var result = await _repo.ListAsync(isActive: null, q: null, CancellationToken.None);
                result.Should().NotBeNull();

                await LogResult(nameof(ListLocations_ShouldReturnAll), true, new { }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(ListLocations_ShouldReturnAll), false, new { }, 500, ex.Message);
                throw;
            }
        }

        // ---------------- UPDATE ----------------
        [Fact]
        public async Task UpdateLocation_ShouldUpdateInDb()
        {
            // Arrange: Insert a location first
            var location = new AttendanceLocation
            {
                LocationName = "UpdateTest",
                Latitude = 1,
                Longitude = 2,
                RadiusMeters = 10,
                IsActive = true,
                CreatedBy = 1,
                CreatedAt = DateTime.UtcNow
            };
            _dbContext.AttendanceLocations.Add(location);
            await _dbContext.SaveChangesAsync();

            var dto = new LocationUpdateDto("UpdatedName", 11.1m, 22.2m, 100, false, true);
            try
            {
                var result = await _repo.UpdateAsync(location.LocationId, dto, editedBy: 2, reasonText: "UpdateTest", CancellationToken.None);
                result.Should().NotBeNull();
                result.LocationName.Should().Be("UpdatedName");

                var updated = await _dbContext.AttendanceLocations.FindAsync(location.LocationId);
                updated!.LocationName.Should().Be("UpdatedName");

                await LogResult(nameof(UpdateLocation_ShouldUpdateInDb), true, new { locationId = location.LocationId, dto }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdateLocation_ShouldUpdateInDb), false, new { locationId = location.LocationId, dto }, 500, ex.Message);
                throw;
            }
        }

        [Fact]
        public async Task UpdateLocation_ShouldFail_WhenIdInvalid()
        {
            int invalidId = 0;
            var dto = new LocationUpdateDto("Name", 1, 1, 1, false, true);
            try
            {
                Func<Task> act = async () => await _repo.UpdateAsync(invalidId, dto, 2, "reason", CancellationToken.None);
                await act.Should().ThrowAsync<ArgumentException>();

                await LogResult(nameof(UpdateLocation_ShouldFail_WhenIdInvalid), true, new { invalidId, dto }, 400);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdateLocation_ShouldFail_WhenIdInvalid), false, new { invalidId, dto }, 500, ex.Message);
                throw;
            }
        }

        // ---------------- ACTIVATE ----------------
        [Fact]
        public async Task ActivateLocation_ShouldSetActive()
        {
            // Arrange: Insert a location first
            var location = new AttendanceLocation
            {
                LocationName = "ActivateTest",
                Latitude = 1,
                Longitude = 2,
                RadiusMeters = 10,
                IsActive = false,
                CreatedBy = 1,
                CreatedAt = DateTime.UtcNow
            };
            _dbContext.AttendanceLocations.Add(location);
            await _dbContext.SaveChangesAsync();

            try
            {
                await _repo.ActivateAsync(location.LocationId, true, editedBy: 2, reasonText: "ActivateTest", CancellationToken.None);

                var updated = await _dbContext.AttendanceLocations.FindAsync(location.LocationId);
                updated!.IsActive.Should().BeTrue();

                await LogResult(nameof(ActivateLocation_ShouldSetActive), true, new { locationId = location.LocationId }, 204);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(ActivateLocation_ShouldSetActive), false, new { locationId = location.LocationId }, 500, ex.Message);
                throw;
            }
        }

        // ---------------- DELETE ----------------
        [Fact]
        public async Task DeleteLocation_ShouldSetInactive()
        {
            // Arrange: Insert a location first
            var location = new AttendanceLocation
            {
                LocationName = "DeleteTest",
                Latitude = 1,
                Longitude = 2,
                RadiusMeters = 10,
                IsActive = true,
                CreatedBy = 1,
                CreatedAt = DateTime.UtcNow
            };
            _dbContext.AttendanceLocations.Add(location);
            await _dbContext.SaveChangesAsync();

            try
            {
                await _repo.SoftDeleteAsync(location.LocationId, editedBy: 2, reasonText: "DeleteTest", CancellationToken.None);

                var deleted = await _dbContext.AttendanceLocations.FindAsync(location.LocationId);
                deleted!.IsActive.Should().BeFalse();

                await LogResult(nameof(DeleteLocation_ShouldSetInactive), true, new { locationId = location.LocationId }, 204);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(DeleteLocation_ShouldSetInactive), false, new { locationId = location.LocationId }, 500, ex.Message);
                throw;
            }
        }
    }
}
*/