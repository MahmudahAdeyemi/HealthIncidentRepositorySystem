using System.Text.Json;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Application.Service;

public class ExternalGoogleMapService(
    IConfiguration configuration,
    HttpClient httpClient,
    ILogger<ExternalGoogleMapService> logger) : IExternalGoogleMapService
{
    private readonly string _apiKey = configuration["GoogleMaps:ApiKey"];

    public async Task<string?> GeoCodingCoordinate(Coordinate coordinate)
    {
        var url = $"https://maps.googleapis.com/maps/api/geocode/json?latlng={coordinate.Latitude},{coordinate.Longitude}&key={_apiKey}";
        var response = await httpClient.GetAsync(url);
        var json = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<GeoCodingResponse>(json);
        if (result is not null && result.Results.Count != 0) return result.Results[0].FormattedAddress;
        logger.LogError("No results returned from {Url}", url);
        return null;
    }
}