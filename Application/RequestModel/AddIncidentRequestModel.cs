using Domain.Enum;
using Domain.ValueObjects;

namespace Application.RequestModel;

public record AddIncidentRequestModel
{
    public string? Description { get; set; }
    public string Symptoms { get; set; }
    public DateTime CreatedAt { get; set; }
    public string MediaUrl { get; set; }
    public string? Name { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public ReportType Type { get; set; }
    public string? Notes { get; set; }
    public IncidentStatus Status { get; set; }
    public string Token { get; set; }
}