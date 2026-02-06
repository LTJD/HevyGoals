using HevyGoalsApi.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MongoDB.Driver;

namespace HevyGoalsApi.Tests;

public class HevyGoalsApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the existing DbContext registration
            services.RemoveAll(typeof(DbContextOptions<HevyGoalsDbContext>));
            services.RemoveAll(typeof(HevyGoalsDbContext));

            // Use a test MongoDB database
            var mongoConnectionString = "mongodb://localhost:27017";
            var mongoDatabaseName = "HevyGoalsTestDb";

            services.AddDbContext<HevyGoalsDbContext>(options =>
                options.UseMongoDB(new MongoClient(mongoConnectionString), mongoDatabaseName));

            // Build the service provider
            var sp = services.BuildServiceProvider();

            // Create a scope to obtain a reference to the database context
            using (var scope = sp.CreateScope())
            {
                var scopedServices = scope.ServiceProvider;
                var db = scopedServices.GetRequiredService<HevyGoalsDbContext>();

                // Clean the test database before each test run
                try
                {
                    var client = new MongoClient(mongoConnectionString);
                    client.DropDatabase(mongoDatabaseName);
                }
                catch
                {
                    // If MongoDB is not available, tests will fail with clear error
                }
            }
        });
    }
}
