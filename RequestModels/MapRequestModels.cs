using System.Text.Json;
using System.Text.Json.Serialization;

namespace Eato.Api.RequestModels;

public class PlaceDetailsRequestModel
{
    [JsonPropertyName("placeId")]
    public string PlaceId { get; set; } = string.Empty;

    [JsonPropertyName("getFullPhotos")]
    public bool GetFullPhotos { get; set; }

    [JsonPropertyName("photo")]
    public bool Photo { get; set; }

    [JsonPropertyName("includeEditorialSummary")]
    public bool IncludeEditorialSummary { get; set; }

    [JsonPropertyName("includeGenerativeSummary")]
    public bool IncludeGenerativeSummary { get; set; }

    [JsonPropertyName("includeReviews")]
    public bool IncludeReviews { get; set; }

    [JsonPropertyName("includePriceRange")]
    public bool IncludePriceRange { get; set; }

    [JsonPropertyName("includeRegularOpeningHours")]
    public bool IncludeRegularOpeningHours { get; set; }

    [JsonPropertyName("includeRestroom")]
    public bool IncludeRestroom { get; set; }

    [JsonPropertyName("includeGoogleMapsUri")]
    public bool IncludeGoogleMapsUri { get; set; }
}

public class ComputeRoutesRequestModel
{
    [JsonPropertyName("origin")]
    public JsonElement Origin { get; set; }

    [JsonPropertyName("destination")]
    public JsonElement Destination { get; set; }

    [JsonPropertyName("intermediates")]
    public List<JsonElement>? Intermediates { get; set; }

    [JsonPropertyName("travelMode")]
    public string? TravelMode { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalOptions { get; set; }
}