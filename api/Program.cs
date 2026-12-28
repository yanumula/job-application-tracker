using System.Text.Json.Serialization;
using JobApplicationTracker.Api.Data;
using JobApplicationTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

    if (!string.IsNullOrWhiteSpace(connectionString)
        && connectionString.Contains("Server=", StringComparison.OrdinalIgnoreCase))
    {
        options.UseSqlServer(connectionString);
    }
    else
    {
        options.UseSqlite(connectionString ?? "Data Source=job-applications.db");
    }
});

var allowedOrigins = builder.Configuration.GetSection("FrontendOrigins").Get<string[]>()
    ?? ["http://localhost:4200"];

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();

    if (!await db.JobApplications.AnyAsync())
    {
        db.JobApplications.AddRange(
            new JobApplication
            {
                Company = "Contoso",
                Role = "Software Engineer",
                Status = ApplicationStatus.Applied,
                AppliedDate = new DateOnly(2026, 12, 1),
                Notes = "Submitted through the company careers page."
            },
            new JobApplication
            {
                Company = "Fabrikam",
                Role = "Frontend Developer",
                Status = ApplicationStatus.Interview,
                AppliedDate = new DateOnly(2026, 11, 18),
                Notes = "Technical interview scheduled."
            },
            new JobApplication
            {
                Company = "Northwind",
                Role = "Full Stack Developer",
                Status = ApplicationStatus.Offer,
                AppliedDate = new DateOnly(2026, 10, 25),
                Notes = "Offer received; reviewing benefits."
            });
        await db.SaveChangesAsync();
    }
}

app.Run();
