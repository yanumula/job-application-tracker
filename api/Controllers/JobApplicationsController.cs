using JobApplicationTracker.Api.Data;
using JobApplicationTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobApplicationTracker.Api.Controllers;

[ApiController]
[Route("api/job-applications")]
public class JobApplicationsController(ApplicationDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<JobApplication>>> GetAll(
        [FromQuery] ApplicationStatus? status,
        [FromQuery] string? company)
    {
        var query = context.JobApplications.AsNoTracking();

        if (status.HasValue)
        {
            query = query.Where(application => application.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(company))
        {
            var search = company.Trim();
            query = query.Where(application =>
                EF.Functions.Like(application.Company, $"%{search}%"));
        }

        var applications = await query
            .OrderByDescending(application => application.AppliedDate)
            .ThenBy(application => application.Company)
            .ToListAsync();

        return Ok(applications);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<JobApplication>> GetById(int id)
    {
        var application = await context.JobApplications.FindAsync(id);
        return application is null ? NotFound() : Ok(application);
    }

    [HttpPost]
    public async Task<ActionResult<JobApplication>> Create(JobApplicationRequest request)
    {
        var application = Map(request);
        context.JobApplications.Add(application);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = application.Id }, application);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, JobApplicationRequest request)
    {
        var application = await context.JobApplications.FindAsync(id);
        if (application is null)
        {
            return NotFound();
        }

        application.Company = request.Company.Trim();
        application.Role = request.Role.Trim();
        application.Status = request.Status!.Value;
        application.AppliedDate = request.AppliedDate!.Value;
        application.Notes = string.IsNullOrWhiteSpace(request.Notes)
            ? null
            : request.Notes.Trim();

        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var application = await context.JobApplications.FindAsync(id);
        if (application is null)
        {
            return NotFound();
        }

        context.JobApplications.Remove(application);
        await context.SaveChangesAsync();
        return NoContent();
    }

    private static JobApplication Map(JobApplicationRequest request)
    {
        return new JobApplication
        {
            Company = request.Company.Trim(),
            Role = request.Role.Trim(),
            Status = request.Status!.Value,
            AppliedDate = request.AppliedDate!.Value,
            Notes = string.IsNullOrWhiteSpace(request.Notes)
                ? null
                : request.Notes.Trim()
        };
    }
}
