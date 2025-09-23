using HRMS_Domain.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_UnitTests.TestHelpers
{
    public class TestDbFixture : IDisposable
    {
        private readonly string _connectionString;
        private readonly DbContextOptions<HRMSDbContext> _options;

        public TestDbFixture()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            _connectionString = config.GetConnectionString("DefaultConnection")!;
            _options = new DbContextOptionsBuilder<HRMSDbContext>()
                .UseNpgsql(_connectionString)
                .Options;
        }

        public HRMSDbContext CreateContext() => new HRMSDbContext(_options);

        public void Dispose()
        {
            // optional cleanup
        }
    }
}
