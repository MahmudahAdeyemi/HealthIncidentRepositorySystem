using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IIncidentRepository
{
    Task Add(Incident incident);
    Task<Incident?> GetIncidentById(Guid incidentId);
    Task Update(Incident incident);
    Task<List<Incident>> GetIncidents();
}