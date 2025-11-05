using System.Text.Json.Serialization;
using Domain.Enum;

namespace Application.RequestModel;

public record UpdateIncidentRequestModel
{
    [JsonIgnore]
    public Guid IncidentId { get; set; }
    public IncidentStatus Status { get; set; }
    
    public string? RejectionReason { get; set; }
}