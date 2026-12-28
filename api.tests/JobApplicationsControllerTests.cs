using JobApplicationTracker.Api.Controllers;
using JobApplicationTracker.Api.Data;
using JobApplicationTracker.Api.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace JobApplicationTracker.Api.Tests;

public class JobApplicationsControllerTests : IDisposable
{
    private readonly SqliteConnection connection;
    private readonly ApplicationDbContext context;
    private readonly JobApplicationsController controller;

    public JobApplicationsControllerTests()
    {
        connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .Options;

        context = new ApplicationDbContext(options);
        context.Database.EnsureCreated();
        controller = new JobApplicationsController(context);
    }

    [Fact]
    public async Task CreateAddsApplicationAndReturnsCreatedResult()
    {
        var request = new JobApplicationRequest
        {
            Company = "Contoso",
            Role = "Developer",
            Status = ApplicationStatus.Applied,
            AppliedDate = new DateOnly(2026, 12, 1),
            Notes = "Test application"
        };

        var result = await controller.Create(request);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var application = Assert.IsType<JobApplication>(created.Value);
        Assert.Equal("Contoso", application.Company);
        Assert.Equal(1, await context.JobApplications.CountAsync());
    }

    [Fact]
    public async Task GetAllFiltersByStatusAndCompany()
    {
        context.JobApplications.AddRange(
            new JobApplication
            {
                Company = "Contoso",
                Role = "Developer",
                Status = ApplicationStatus.Applied,
                AppliedDate = new DateOnly(2026, 12, 1)
            },
            new JobApplication
            {
                Company = "Fabrikam",
                Role = "Designer",
                Status = ApplicationStatus.Interview,
                AppliedDate = new DateOnly(2026, 11, 1)
            });
        await context.SaveChangesAsync();

        var result = await controller.GetAll(ApplicationStatus.Applied, "Cont");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var applications = Assert.IsAssignableFrom<IEnumerable<JobApplication>>(ok.Value);
        Assert.Single(applications);
        Assert.Equal("Contoso", applications.First().Company);
    }

    [Fact]
    public async Task UpdateReturnsNotFoundForMissingApplication()
    {
        var request = new JobApplicationRequest
        {
            Company = "Missing",
            Role = "Developer",
            Status = ApplicationStatus.Rejected,
            AppliedDate = new DateOnly(2026, 10, 1)
        };

        var result = await controller.Update(999, request);

        Assert.IsType<NotFoundResult>(result);
    }

    public void Dispose()
    {
        context.Dispose();
        connection.Dispose();
    }
}
