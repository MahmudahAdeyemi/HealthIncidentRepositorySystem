using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.RequestModel;
using Domain.Entities;
using Domain.Enum;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;
[ApiController]
[Route("incidents")]
public class IncidentController(IIncidentService incidentService, ILogger<IncidentController> logger, IAnalyzedIncidentService analyzedIncidentService)
    : Controller
{
    private readonly ILogger<IncidentController> _logger = logger;

    [HttpPost]
    public async Task<IActionResult> ReportIncident([FromBody] AddIncidentRequestModel requestModel)
    {
        await incidentService.ReportIncident(requestModel);
        return Ok();
        
    }

    [HttpPatch("{incidentId:guid}")]
    public async Task<IActionResult> UpdateIncidentStatus([FromRoute]Guid incidentId, [FromBody] UpdateIncidentRequestModel request)
    {
        request.IncidentId = incidentId;
        await incidentService.UpdateIncidentStatus(request);
        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> GetAllIncidents()
    {
        var result = await incidentService.GetAllIncidents();
        return Ok(result);
    }

    [HttpGet("{incidentId:guid}")]
    public async Task<IActionResult> GetIncidentById(Guid incidentId)
    {
        var result = await incidentService.GetIncidentById(incidentId);
        return Ok(result);
    }

    [HttpPost("{incidentId:guid}/analyze")]
    public async Task<IActionResult> AnalyzeIncident(Guid incidentId)
    {
        var response = await analyzedIncidentService.AnalyzeIncident(incidentId);
        return Ok(response);
    }
    
    [HttpPost("/analyzed")]
    public async Task<IActionResult> AnalyzedIncident([FromBody] AnalyzedIncidentDTO request)
    {
        await analyzedIncidentService.AnalyzedIncident(request);
        return Ok();
    }
}