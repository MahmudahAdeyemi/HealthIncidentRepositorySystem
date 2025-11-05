using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class IncidentRepository : IIncidentRepository
{
    private readonly ApplicationDbContext _context;

    public IncidentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Add(Incident incident)
    {
        await _context.Incidents.AddAsync(incident);
        await _context.SaveChangesAsync();
    }

    public async Task<Incident?> GetIncidentById(Guid incidentId)
    {
        return await _context.Incidents.FirstOrDefaultAsync(x => x.Id == incidentId);
    }

    public async Task Update(Incident incident)
    {
        _context.Incidents.Update(incident);
        await _context.SaveChangesAsync();
    }
    public async Task<List<Incident>> GetIncidents()
    {
        return await _context.Incidents.ToListAsync();
    }
}