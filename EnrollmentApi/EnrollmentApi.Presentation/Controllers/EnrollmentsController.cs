using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using EnrollmentApi.Application.Interfaces;
using EnrollmentApi.Application.Models;
using EnrollmentApi.Application.Services;
using EnrollmentApi.Domain.Repositories;

namespace EnrollmentApi.Presentation.Controllers;

[ApiController]
[Route("api/enrollments")]
public class EnrollmentsController : ControllerBase
{
    private readonly IEnrollmentService _enrollmentService;

    public EnrollmentsController(IEnrollmentService enrollmentService)
    {
        _enrollmentService = enrollmentService;
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] EnrollmentRequest req)
    {
        var resp = await _enrollmentService.AddEnrollmentAsync(req);
        return Ok(resp);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get([FromRoute] int id)
    {
        var resp = await _enrollmentService.GetEnrollmentAsync(id);
        if (resp == null)
        {
            return NotFound();
        }
        return Ok(resp);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _enrollmentService.GetAllEnrollmentsAsync();
        return Ok(list);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put([FromRoute] int id, [FromBody] EnrollmentRequest req)
    {
        var resp = await _enrollmentService.UpdateEnrollmentAsync(id, req);
        return Ok(resp);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var resp = await _enrollmentService.DeleteEnrollmentAsync(id);
        return Ok(resp);
    }

    [HttpPost("bulk")]
    public async Task<IActionResult> BulkPost([FromBody] List<EnrollmentRequest> requests)
    {
        if (requests == null || requests.Count == 0)
        {
            return BadRequest("No data provided");
        }

        await _enrollmentService.BulkAddEnrollmentsAsync(requests);
        return Ok(new { message = $"Successfully processed {requests.Count} records" });
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] string q = null,
        [FromQuery] string state = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null)
    {
        var results = await _enrollmentService.SearchEnrollmentAsync(q, state, from, to);
        return Ok(results);
    }
}