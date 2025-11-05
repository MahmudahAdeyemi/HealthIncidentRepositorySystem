using Domain.Enum;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Incident : BaseEntity
{
    public DateTime TimeStamp { get; set; }
    public string MediaUrl { get; set; }
    public string? Name { get; set; }
    public Coordinate? Coordinate { get; set; }
    public ReportType Type { get; set; }
    public string? Notes { get; set; }
    public string? Description { get; set; }
    public string Symptoms { get; set; }
    public IncidentStatus Status { get; set; }
    public string DeviceToken {get; set;}

}