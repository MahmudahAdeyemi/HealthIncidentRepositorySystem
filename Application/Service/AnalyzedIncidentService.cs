using System.Text;
using System.Text.Json;
using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.ResponseModel;
using Domain.Entities;
using Domain.Enum;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Application.Service;

public class AnalyzedIncidentService
{
    private readonly ILogger<AnalyzedIncidentService> _logger;
    private readonly IIncidentRepository _incidentRepository;
    private readonly IAnalyzedIncidentRepository _analyzedIncidentRepository;
    private readonly string _deviceToken;
    private readonly HttpClient _httpClient;

    public AnalyzedIncidentService(ILogger<AnalyzedIncidentService> logger, IIncidentRepository incidentRepository, IAnalyzedIncidentRepository analyzedIncidentRepository, IConfiguration configuration, HttpClient httpClient)
    {
        _logger = logger;
        _incidentRepository = incidentRepository;
        _analyzedIncidentRepository = analyzedIncidentRepository;
        _deviceToken = configuration["SystemSettings:DeviceToken"];
        _httpClient = httpClient;
    }

    public async Task<BaseResponse> AnalyzeIncident(Guid incidentId)
    {
        var incident = await _incidentRepository.GetIncidentById(incidentId);
        if (incident == null)
        {
            _logger.LogError($"Incident with id {incidentId} was not found");
        }

        var payload = new
        {
            url = incident.MediaUrl,
            description = incident.Description,
            reported_at = incident.TimeStamp,
            incident_id = incident.Id,
            device_token = _deviceToken,
            report_type = incident.Type,
            note = incident.Notes,
            symptoms = incident.Symptoms
        };
        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var url = "";
        var response = await _httpClient.PostAsync(url, content);
        var responseBody = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogInformation("Failed to send payload");
            return new BaseResponse
            {
                Status = false,
                Message = $"Request failed with status {response.StatusCode}"
            };
        }
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var result = JsonSerializer.Deserialize<BaseResponse>(responseBody, options);
        _logger.LogInformation(result?.Message);
        return new BaseResponse()
        {
            Status = true,
            Message = "You request has been received, check back later"
        };
    }

    public async Task AnalyzedIncident(AnalyzedIncidentDTO request)
    {
        var incident = await _incidentRepository.GetIncidentById(request.IncidentId);
        if (incident == null)
        {
            _logger.LogInformation("Incident not found");
            return;
        }

        if (!request.IsAnalyzed)
        {
            incident.Status = IncidentStatus.Unanalyzable;
            await _incidentRepository.Update(incident);
            return;
        }
        incident.Status = IncidentStatus.Analyzed;
        await _incidentRepository.Update(incident);
        var analyzedIncident = new AnalyzedIncident()
        {
            ConfidentLevel = request.ConfidentLevel,
            IncidentId = request.IncidentId,
            Report = request.Report,
            Disease = request.Disease,
        };
        await _analyzedIncidentRepository.AddAsync(analyzedIncident);
        
    }
}