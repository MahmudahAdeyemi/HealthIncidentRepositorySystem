using System.Text.Json.Serialization;

namespace Domain.Entities;

public class GeoCodingResponse
{
    [JsonPropertyName("results")]
    public List<GeocodingResult> Results { get; set; }

    [JsonPropertyName("status")]
    public string Status { get; set; }
}
public class GeocodingResult
{
    [JsonPropertyName("formatted_address")]
    public string FormattedAddress { get; set; }

    [JsonPropertyName("geometry")]
    public Geometry Geometry { get; set; }

    [JsonPropertyName("place_id")]
    public string PlaceId { get; set; }

    [JsonPropertyName("types")]
    public List<string> Types { get; set; }
}
public class Geometry
{
    [JsonPropertyName("location")]
    public Location Location { get; set; }
}

public class Location
{
    [JsonPropertyName("lat")]
    public double Lat { get; set; }

    [JsonPropertyName("lng")]
    public double Lng { get; set; }
}