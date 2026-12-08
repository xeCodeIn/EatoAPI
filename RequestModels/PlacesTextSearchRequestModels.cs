using System.Text.Json.Serialization;

namespace Eato.Api.RequestModels;

public class PlacesTextSearchRequestModel
{
    [JsonPropertyName("textQuery")]
    public string TextQuery { get; set; } = string.Empty;

    [JsonPropertyName("languageCode")]
    public string? LanguageCode { get; set; }

    [JsonPropertyName("regionCode")]
    public string? RegionCode { get; set; }

    [JsonPropertyName("rankPreference")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public PlacesTextSearchRankPreference? RankPreference { get; set; }

    [JsonPropertyName("includedType")]
    public string? IncludedType { get; set; }

    [JsonPropertyName("openNow")]
    public bool? OpenNow { get; set; }

    [JsonPropertyName("minRating")]
    public double? MinRating { get; set; }

    [JsonPropertyName("maxResultCount")]
    public int? MaxResultCount { get; set; }

    [JsonPropertyName("pageSize")]
    public int? PageSize { get; set; }

    [JsonPropertyName("pageToken")]
    public string? PageToken { get; set; }

    [JsonPropertyName("priceLevels")]
    public List<PlacesTextSearchPriceLevel>? PriceLevels { get; set; }

    [JsonPropertyName("strictTypeFiltering")]
    public bool? StrictTypeFiltering { get; set; }

    [JsonPropertyName("locationBias")]
    public PlacesTextSearchLocationBiasModel? LocationBias { get; set; }

    [JsonPropertyName("locationRestriction")]
    public PlacesTextSearchLocationRestrictionModel? LocationRestriction { get; set; }

    [JsonPropertyName("evOptions")]
    public PlacesTextSearchEvOptionsModel? EvOptions { get; set; }

    [JsonPropertyName("includePureServiceAreaBusinesses")]
    public bool? IncludePureServiceAreaBusinesses { get; set; }

    [JsonPropertyName("includeFutureOpeningBusinesses")]
    public bool? IncludeFutureOpeningBusinesses { get; set; }

    [JsonIgnore]
    public string? FieldMask { get; set; }
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PlacesTextSearchRankPreference
{
    RELEVANCE,
    DISTANCE
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PlacesTextSearchPriceLevel
{
    PRICE_LEVEL_UNSPECIFIED,
    PRICE_LEVEL_FREE,
    PRICE_LEVEL_INEXPENSIVE,
    PRICE_LEVEL_MODERATE,
    PRICE_LEVEL_EXPENSIVE,
    PRICE_LEVEL_VERY_EXPENSIVE
}

public class PlacesTextSearchLocationBiasModel
{
    [JsonPropertyName("circle")]
    public PlacesTextSearchCircleModel? Circle { get; set; }

    [JsonPropertyName("rectangle")]
    public PlacesTextSearchViewportModel? Rectangle { get; set; }
}

public class PlacesTextSearchLocationRestrictionModel
{
    [JsonPropertyName("rectangle")]
    public PlacesTextSearchViewportModel? Rectangle { get; set; }
}

public class PlacesTextSearchCircleModel
{
    [JsonPropertyName("center")]
    public PlacesTextSearchLatLngModel? Center { get; set; }

    [JsonPropertyName("radius")]
    public double? Radius { get; set; }
}

public class PlacesTextSearchViewportModel
{
    [JsonPropertyName("low")]
    public PlacesTextSearchLatLngModel? Low { get; set; }

    [JsonPropertyName("high")]
    public PlacesTextSearchLatLngModel? High { get; set; }
}

public class PlacesTextSearchLatLngModel
{
    [JsonPropertyName("latitude")]
    public double? Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double? Longitude { get; set; }
}

public class PlacesTextSearchEvOptionsModel
{
    [JsonPropertyName("minimumChargingRateKw")]
    public double? MinimumChargingRateKw { get; set; }

    [JsonPropertyName("connectorTypes")]
    public List<PlacesTextSearchEvConnectorType>? ConnectorTypes { get; set; }
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PlacesTextSearchEvConnectorType
{
    EV_CONNECTOR_TYPE_UNSPECIFIED,
    EV_CONNECTOR_TYPE_OTHER,
    EV_CONNECTOR_TYPE_J1772,
    EV_CONNECTOR_TYPE_TYPE_2,
    EV_CONNECTOR_TYPE_CHADEMO,
    EV_CONNECTOR_TYPE_CCS_COMBO_1,
    EV_CONNECTOR_TYPE_CCS_COMBO_2,
    EV_CONNECTOR_TYPE_TESLA,
    EV_CONNECTOR_TYPE_UNSPECIFIED_GB_T,
    EV_CONNECTOR_TYPE_UNSPECIFIED_WALL_OUTLET
}