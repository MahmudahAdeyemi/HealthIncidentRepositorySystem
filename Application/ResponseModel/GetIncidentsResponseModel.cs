using Application.DTOs;

namespace Application.ResponseModel;

public record GetIncidentsResponseModel : BaseResponse
{
    public List<IncidentDTO> Data { get; set; } = [];
}