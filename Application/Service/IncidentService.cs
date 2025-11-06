using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.RequestModel;
using Application.ResponseModel;
using Domain.Entities;
using Domain.Enum;
using Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace Application.Service;
public class IncidentService : IIncidentService
{
    private readonly IIncidentRepository _repository;
    private readonly ILogger<IncidentService> _logger;
    private readonly IFirebaseService _firebaseService;

    public IncidentService(IIncidentRepository repository, ILogger<IncidentService> logger, IFirebaseService firebaseService)
    {
        _repository = repository;
        _logger = logger;
        _firebaseService = firebaseService;
    }


    public async Task ReportIncident(AddIncidentRequestModel request)
    {
        _logger.LogInformation("Adding incident");
        var incident = new Incident()
        {
            TimeStamp = request.CreatedAt,
            Description = request.Description,
            Notes = request.Notes,
            Type = request.Type,
            Coordinate = new Coordinate(request.Latitude,request.Longitude),
            MediaUrl = request.MediaUrl,
            Name = request.Name,
            Symptoms = request.Symptoms,
            Status = request.Status,
            DeviceToken = request.Token
        };
        await _repository.Add(incident);
        _logger.LogInformation("Incident added successfully");
    }

    public async Task UpdateIncidentStatus(UpdateIncidentRequestModel request)
    {
        _logger.LogInformation("Updating incident of  id: {IncidentId}", request.IncidentId);
        var incident = await _repository.GetIncidentById(request.IncidentId);
        if (incident == null)
        {
            _logger.LogError("Incident with id: {IncidentId} not found", request.IncidentId);
            return;
        }
        incident.Status = request.Status;
        await _repository.Update(incident);
        _logger.LogInformation("Incident updated successfully");
        _logger.LogInformation("Sending notification");
        await _firebaseService.SendNotification(incident.Id.ToString(), request.RejectionReason ,incident.Status, incident.DeviceToken);
    }

    public async Task<GetIncidentResponseModel> GetIncidentById(Guid incidentId)
    {
        _logger.LogInformation("Getting incident of id: {IncidentId}", incidentId);
        var incident = await _repository.GetIncidentById(incidentId);
        if (incident == null)
        {
            _logger.LogInformation("Incident not found");
        }

        return new GetIncidentResponseModel()
        {
            Data = new IncidentDTO()
            {
                Id = incident.Id,
                CreatedAt = incident.CreatedAt,
                Description = incident.Description,
                Notes = incident.Notes,
                MediaUrl = incident.MediaUrl,
                Name = incident.Name,
                Coordinate = incident.Coordinate,
                Type = incident.Type.ToString(),
                Symptoms = incident.Symptoms,
                Status = incident.Status.ToString(),
                Token = incident.DeviceToken
            },
            Message = "Successfully returned incident",
            Status = true
        };
    }

    public async Task<GetIncidentsResponseModel> GetAllIncidents()
    {
        var incidents =await _repository.GetIncidents();
        if (incidents.Count == 0)
        {
            _logger.LogInformation("No Incidents found");
        }

        return new GetIncidentsResponseModel()
        {
            Message = "Successfully returned incidents",
            Status = true,
            Data = incidents.Select(x => new IncidentDTO()
            {
                Id = x.Id,  
                CreatedAt = x.CreatedAt,
                Description = x.Description,
                Notes = x.Notes,
                MediaUrl = x.MediaUrl,
                Name = x.Name,
                Coordinate = x.Coordinate,
                Type = x.Type.ToString(),
                Symptoms = x.Symptoms,
                Status = x.Status.ToString(),
                Token = x.DeviceToken
            }).ToList()
        };
    }
}