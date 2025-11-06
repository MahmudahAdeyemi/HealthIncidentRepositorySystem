namespace Application.DTOs;

public record AnalyzedIncidentDTO
{
    public Guid IncidentId { get; set; }
    public string DeviceToken { get; set; }
    public bool IsAnalyzed { get; set; }
    public double ConfidentLevel{get;set;}
    public string Disease{get;set;}
    public string Report{get;set;}
}