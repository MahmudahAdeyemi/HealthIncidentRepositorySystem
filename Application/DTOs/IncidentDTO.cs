using Domain.ValueObjects;

namespace Application.DTOs;

public record IncidentDTO
{
    public Guid Id { get; init; }
    public DateTime CreatedAt { get; set; }
    public string MediaUrl { get; set; }
    public string? Name { get; set; }
    public Coordinate? Coordinate { get; set; }
    public string Type { get; set; }
    public string? Notes { get; set; }
    public string? Description { get; set; }
    public string Symptoms { get; set; }
    public string Status { get; set; }
    public string Token { get; set; }
}