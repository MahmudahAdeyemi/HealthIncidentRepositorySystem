namespace Domain.Entities;

public class AnalyzedIncident : BaseEntity
{
    public Guid IncidentId { get; set; }
    public Incident Incident { get; set; }
    public string Report{get;set;}
    public double ConfidentLevel { get; set; }
    public string Disease{get;set;}
}