using Application.RequestModel;
using Application.ResponseModel;
using Domain.Enum;

namespace Application.Interfaces.Services;

public interface IIncidentService
{
    Task ReportIncident(AddIncidentRequestModel request);
    Task UpdateIncidentStatus(UpdateIncidentRequestModel request);
    Task<GetIncidentResponseModel> GetIncidentById(Guid incidentId);
    Task<GetIncidentsResponseModel> GetAllIncidents();
}