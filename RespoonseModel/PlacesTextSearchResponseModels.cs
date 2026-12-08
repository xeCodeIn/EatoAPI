using System.Text.Json;
using System.Text.Json.Serialization;

public class PlacesTextSearchResponseModel
{
    [JsonPropertyName("places")]
    public List<PlacesTextSearchPlaceModel>? Places { get; set; }

    [JsonPropertyName("nextPageToken")]
    public string? NextPageToken { get; set; }

    [JsonPropertyName("searchUri")]
    public string? SearchUri { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}

public class PlacesTextSearchPlaceModel
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("displayName")]
    public PlacesTextSearchLocalizedTextModel? DisplayName { get; set; }

    [JsonPropertyName("formattedAddress")]
    public string? FormattedAddress { get; set; }

    [JsonPropertyName("location")]
    public PlacesTextSearchResponseLatLngModel? Location { get; set; }

    [JsonPropertyName("types")]
    public List<string>? Types { get; set; }

    [JsonPropertyName("rating")]
    public double? Rating { get; set; }

    [JsonPropertyName("userRatingCount")]
    public int? UserRatingCount { get; set; }

    [JsonPropertyName("photos")]
    public List<PlacesTextSearchPhotoModel>? Photos { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}

public class PlacesTextSearchLocalizedTextModel
{
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    [JsonPropertyName("languageCode")]
    public string? LanguageCode { get; set; }
}

public class PlacesTextSearchResponseLatLngModel
{
    [JsonPropertyName("latitude")]
    public double? Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double? Longitude { get; set; }
}

public class PlacesTextSearchPhotoModel
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("widthPx")]
    public int? WidthPx { get; set; }

    [JsonPropertyName("heightPx")]
    public int? HeightPx { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}

public class PlacesTextSearchApiErrorModel
{
    [JsonPropertyName("error")]
    public PlacesTextSearchApiErrorDetailModel? Error { get; set; }
}

public class PlacesTextSearchApiErrorDetailModel
{
    [JsonPropertyName("code")]
    public int? Code { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }
}