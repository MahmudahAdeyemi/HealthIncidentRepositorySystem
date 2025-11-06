using Application.DTOs;
using Application.ResponseModel;

namespace Application.Interfaces.Services;

public interface IAnalyzedIncidentService
{
    Task<BaseResponse> AnalyzeIncident(Guid incidentId);
    Task AnalyzedIncident(AnalyzedIncidentDTO request);
}