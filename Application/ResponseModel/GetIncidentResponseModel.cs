using Application.DTOs;

namespace Application.ResponseModel;

public record GetIncidentResponseModel : BaseResponse
{
    public IncidentDTO Data { get; set; }
}