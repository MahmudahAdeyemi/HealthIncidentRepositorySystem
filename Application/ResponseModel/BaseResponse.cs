namespace Application.ResponseModel;

public record BaseResponse
{
    public string Message { get; set; }
    public bool Status { get; set; }
}