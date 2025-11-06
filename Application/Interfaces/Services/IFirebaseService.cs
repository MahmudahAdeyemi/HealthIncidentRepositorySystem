using Domain.Enum;

namespace Application.Interfaces.Services;

public interface IFirebaseService
{
    Task SendNotification(string incidentId, string? rejectionReason,IncidentStatus status, string token);
}