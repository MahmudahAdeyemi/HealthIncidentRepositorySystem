using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Repositories;

public class AnalyzedIncidentRepository : IAnalyzedIncidentRepository
{
    private readonly ApplicationDbContext _context;
    public AnalyzedIncidentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(AnalyzedIncident analyzedIncident)
    {
        await _context.AddAsync(analyzedIncident);
        await _context.SaveChangesAsync();
    }
}