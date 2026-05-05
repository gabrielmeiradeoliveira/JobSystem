using JobSystem.Application.Dtos;
using JobSystem.Application.Interface.Service;
using Microsoft.AspNetCore.Mvc;

namespace JobSystem.Api.Controllers;

[ApiController]
[Route("jobs")]
public class JobsController : ControllerBase
{
    private readonly IJobService _jobService;

    public JobsController(IJobService jobService)
    {
        _jobService = jobService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateJob([FromBody] CreateJobRequestDto dto)
    {
        await _jobService.CreateJob(dto);
        return Accepted();
    }
}