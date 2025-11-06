using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IAnalyzedIncidentRepository
{
    Task AddAsync(AnalyzedIncident analyzedIncident);
}