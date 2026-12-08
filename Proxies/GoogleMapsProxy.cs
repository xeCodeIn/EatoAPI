using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Eato.Api.AppException;
using Eato.Api.ExceptionEntities;
using Eato.Api.RequestModels;

public interface IMapProxy
{
    Task<JsonElement> GetCurrentWeather(double latitude, double longitude, CancellationToken cancellationToken = default);
    Task<JsonElement> ComputeRoutes(ComputeRoutesRequestModel requestModel, CancellationToken cancellationToken = default);
    Task<PlacesTextSearchResponseModel> SearchText(PlacesTextSearchRequestModel requestModel, CancellationToken cancellationToken = default);
    Task<JsonElement> SearchPlaces(string query, CancellationToken cancellationToken = default);
    Task<JsonElement> GetPlaceDetails(PlaceDetailsRequestModel requestModel, bool includePremiumFields, CancellationToken cancellationToken = default);
    Task<JsonElement> GetPlaceDetailPhotos(string placeId, CancellationToken cancellationToken = default);
    Task<PlacePhotoMediaResultModel> GetPlacePhotoMedia(string photoResourceName, int? maxWidthPx, int? maxHeightPx, CancellationToken cancellationToken = default);
}

public class GoogleMapsProxy : IMapProxy
{
    private const int PlacesPageSizeMax = 20;
    private const int DefaultRequestTimeoutSeconds = 30;
    private const string DefaultPlacesFieldMask = "places.id,places.displayName.text,places.formattedAddress,places.location,places.types,places.rating,places.userRatingCount,places.photos,nextPageToken";
    private const string RoutesFieldMask = "routes.duration,routes.distanceMeters,routes.polyline,routes.legs";
    private const string AutocompleteFieldMask = "suggestions.placePrediction.placeId,suggestions.placePrediction.text.text,suggestions.placePrediction.structuredFormat.mainText.text,suggestions.placePrediction.structuredFormat.secondaryText.text,suggestions.placePrediction.types,suggestions.queryPrediction.text.text";
    private const string PlaceDetailsFieldMask = "id,displayName,formattedAddress,location,types,rating,userRatingCount,websiteUri,nationalPhoneNumber";

    private readonly HttpClient _httpClient;
    private readonly ILogger<GoogleMapsProxy> _logger;
    private readonly IConfiguration _configuration;
    private readonly IHostEnvironment _hostEnvironment;
    private readonly string _apiKey;
    private readonly string _weatherBaseUrl;
    private readonly string _routesBaseUrl;
    private readonly string _placesBaseUrl;

    public GoogleMapsProxy(HttpClient httpClient, IConfiguration configuration, IHostEnvironment hostEnvironment, ILogger<GoogleMapsProxy> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _hostEnvironment = hostEnvironment;
        _logger = logger;
        var configuredApiKey = configuration["GoogleMaps:ApiKey"];
        _apiKey = !string.IsNullOrWhiteSpace(configuredApiKey)
            ? configuredApiKey
            : Environment.GetEnvironmentVariable("GOOGLE_MAPS_API_KEY") ?? string.Empty;
        _weatherBaseUrl = ResolveBaseUrl(configuration["GoogleMaps:WeatherBaseUrl"], "https://weather.googleapis.com");
        _routesBaseUrl = ResolveBaseUrl(configuration["GoogleMaps:RoutesBaseUrl"], "https://routes.googleapis.com");
        _placesBaseUrl = ResolveBaseUrl(configuration["GoogleMaps:PlacesBaseUrl"], "https://places.googleapis.com");
    }

    public async Task<JsonElement> GetCurrentWeather(double latitude, double longitude, CancellationToken cancellationToken = default)
    {
        EnsureApiKeyConfigured();
        var latitudeValue = Uri.EscapeDataString(latitude.ToString(CultureInfo.InvariantCulture));
        var longitudeValue = Uri.EscapeDataString(longitude.ToString(CultureInfo.InvariantCulture));
        var url = $"{_weatherBaseUrl}/v1/currentConditions:lookup?location.latitude={latitudeValue}&location.longitude={longitudeValue}";
        using var request = CreateRequest(HttpMethod.Get, url);
        return await SendAsync(request, "weather lookup", cancellationToken);
    }

    public async Task<JsonElement> ComputeRoutes(ComputeRoutesRequestModel requestModel, CancellationToken cancellationToken = default)
    {
        EnsureApiKeyConfigured();
        using var request = CreateRequest(HttpMethod.Post, $"{_routesBaseUrl}/directions/v2:computeRoutes", RoutesFieldMask);
        request.Content = JsonContent.Create(requestModel);
        return await SendAsync(request, "route computation", cancellationToken);
    }

    public async Task<JsonElement> SearchPlaces(string query, CancellationToken cancellationToken = default)
    {
        EnsureApiKeyConfigured();
        using var request = CreateRequest(HttpMethod.Post, $"{_placesBaseUrl}/v1/places:autocomplete", AutocompleteFieldMask);
        request.Content = JsonContent.Create(new { input = query });
        return await SendAsync(request, "place autocomplete", cancellationToken);
    }

    public async Task<PlacesTextSearchResponseModel> SearchText(PlacesTextSearchRequestModel requestModel, CancellationToken cancellationToken = default)
    {
        EnsureApiKeyConfigured();
        ValidateTextSearchRequest(requestModel);
        return await SendPlacesSearchAsync("text search", "places:searchText", requestModel, requestModel.FieldMask, cancellationToken);
    }

    public async Task<JsonElement> GetPlaceDetails(PlaceDetailsRequestModel requestModel, bool includePremiumFields, CancellationToken cancellationToken = default)
    {
        EnsureApiKeyConfigured();
        var fieldMask = PlaceDetailsFieldMask.Split(',').ToList();
        if (includePremiumFields)
        {
            if (requestModel.IncludeEditorialSummary) fieldMask.Add("editorialSummary");
            if (requestModel.IncludeGenerativeSummary) fieldMask.Add("generativeSummary");
            if (requestModel.IncludeReviews) fieldMask.Add("reviews");
            if (requestModel.IncludePriceRange) fieldMask.Add("priceRange");
            if (requestModel.IncludeRegularOpeningHours) fieldMask.Add("regularOpeningHours");
            if (requestModel.IncludeRestroom) fieldMask.Add("restroom");
            if (requestModel.IncludeGoogleMapsUri) fieldMask.Add("googleMapsUri");
            if (requestModel.Photo || requestModel.GetFullPhotos) fieldMask.Add("photos");
        }

        var placeId = Uri.EscapeDataString(requestModel.PlaceId);
        using var request = CreateRequest(HttpMethod.Get, $"{_placesBaseUrl}/v1/places/{placeId}", string.Join(',', fieldMask));
        return await SendAsync(request, "place details", cancellationToken);
    }

    public async Task<JsonElement> GetPlaceDetailPhotos(string placeId, CancellationToken cancellationToken = default)
    {
        EnsureApiKeyConfigured();
        var encodedPlaceId = Uri.EscapeDataString(placeId);
        using var request = CreateRequest(HttpMethod.Get, $"{_placesBaseUrl}/v1/places/{encodedPlaceId}", "photos");
        return await SendAsync(request, "place detail photos", cancellationToken);
    }

    public async Task<PlacePhotoMediaResultModel> GetPlacePhotoMedia(string photoResourceName, int? maxWidthPx, int? maxHeightPx, CancellationToken cancellationToken = default)
    {
        EnsureApiKeyConfigured();
        var resourceName = photoResourceName.Trim().TrimStart('/');
        var query = new List<string>();
        if (maxWidthPx.HasValue) query.Add($"maxWidthPx={maxWidthPx.Value}");
        if (maxHeightPx.HasValue) query.Add($"maxHeightPx={maxHeightPx.Value}");
        var queryString = query.Count == 0 ? string.Empty : $"?{string.Join("&", query)}";
        using var request = CreateRequest(HttpMethod.Get, $"{_placesBaseUrl}/v1/{resourceName}/media{queryString}");
        return await SendBinaryAsync(request, "place photo media", cancellationToken);
    }

    private async Task<PlacesTextSearchResponseModel> SendPlacesSearchAsync<TRequest>(string operationName, string endpoint, TRequest requestModel, string? requestedFieldMask, CancellationToken cancellationToken)
    {
        var timeoutSeconds = _configuration.GetValue<int?>("GoogleMaps:PlacesApiTimeoutSeconds") ?? DefaultRequestTimeoutSeconds;
        using var linkedTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        linkedTokenSource.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));
        using var request = CreateRequest(HttpMethod.Post, $"{_placesBaseUrl}/v1/{endpoint}", ResolveTextSearchFieldMask(requestedFieldMask));
        request.Content = JsonContent.Create(requestModel);

        try
        {
            using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, linkedTokenSource.Token);
            var body = await response.Content.ReadAsStringAsync(linkedTokenSource.Token);
            if (!response.IsSuccessStatusCode)
            {
                throw CreateTextSearchAppException(response.StatusCode, body);
            }

            return string.IsNullOrWhiteSpace(body)
                ? new PlacesTextSearchResponseModel()
                : JsonSerializer.Deserialize<PlacesTextSearchResponseModel>(body) ?? new PlacesTextSearchResponseModel();
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new AppException(ExceptionEntity.ExternalServiceError, $"Google Places {operationName} request timed out.");
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (AppException)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Google Places {OperationName} failed unexpectedly.", operationName);
            throw new AppException(ExceptionEntity.ExternalServiceError, $"Google Places {operationName} request failed.");
        }
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string url, string? fieldMask = null)
    {
        var request = new HttpRequestMessage(method, url);
        request.Headers.Add("X-Goog-Api-Key", _apiKey);
        if (!string.IsNullOrWhiteSpace(fieldMask)) request.Headers.Add("X-Goog-FieldMask", fieldMask);
        return request;
    }

    private async Task<JsonElement> SendAsync(HttpRequestMessage request, string operationName, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Google Maps {OperationName} failed with status {StatusCode}: {ResponseBody}", operationName, (int)response.StatusCode, Truncate(body, 2048));
                throw CreateAppException(response.StatusCode);
            }

            using var document = JsonDocument.Parse(string.IsNullOrWhiteSpace(body) ? "{}" : body);
            return document.RootElement.Clone();
        }
        catch (AppException)
        {
            throw;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Google Maps {OperationName} failed unexpectedly.", operationName);
            throw new AppException(ExceptionEntity.ExternalServiceError, "Google Maps request failed.");
        }
    }

    private async Task<PlacePhotoMediaResultModel> SendBinaryAsync(HttpRequestMessage request, string operationName, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogError("Google Maps {OperationName} failed with status {StatusCode}: {ResponseBody}", operationName, (int)response.StatusCode, Truncate(body, 2048));
                throw CreateAppException(response.StatusCode);
            }

            return new PlacePhotoMediaResultModel
            {
                Content = await response.Content.ReadAsByteArrayAsync(cancellationToken),
                ContentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream"
            };
        }
        catch (AppException)
        {
            throw;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Google Maps {OperationName} failed unexpectedly.", operationName);
            throw new AppException(ExceptionEntity.ExternalServiceError, "Google Maps request failed.");
        }
    }

    private void EnsureApiKeyConfigured()
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            throw new AppException(ExceptionEntity.InternalError, "Google Maps API key is not configured.");
        }
    }

    private void ValidateTextSearchRequest(PlacesTextSearchRequestModel requestModel)
    {
        if (requestModel is null || string.IsNullOrWhiteSpace(requestModel.TextQuery))
            throw new AppException(ExceptionEntity.InvalidRequest, "textQuery is required.");
        if (requestModel.PageSize is < 1 or > PlacesPageSizeMax || requestModel.MaxResultCount is < 1 or > PlacesPageSizeMax)
            throw new AppException(ExceptionEntity.InvalidRequest, "Result count must be between 1 and 20.");
        if (requestModel.MinRating is < 0 or > 5)
            throw new AppException(ExceptionEntity.InvalidRequest, "minRating must be between 0 and 5.");
        if (requestModel.LocationBias is not null && requestModel.LocationRestriction is not null)
            throw new AppException(ExceptionEntity.InvalidRequest, "locationBias and locationRestriction cannot both be set.");
        if (requestModel.LocationBias is not null && (requestModel.LocationBias.Circle is null) == (requestModel.LocationBias.Rectangle is null))
            throw new AppException(ExceptionEntity.InvalidRequest, "locationBias must contain either circle or rectangle.");
        if (requestModel.LocationRestriction is not null && requestModel.LocationRestriction.Rectangle is null)
            throw new AppException(ExceptionEntity.InvalidRequest, "locationRestriction.rectangle is required when locationRestriction is provided.");
    }

    private string ResolveTextSearchFieldMask(string? requestFieldMask)
    {
        var configuredMask = _configuration["GoogleMaps:PlacesTextSearchFieldMask"];
        var resolved = string.IsNullOrWhiteSpace(requestFieldMask) ? configuredMask : requestFieldMask;
        resolved = string.IsNullOrWhiteSpace(resolved) ? DefaultPlacesFieldMask : resolved.Trim();
        if (resolved.Contains('*') && (_hostEnvironment.IsProduction() || !_configuration.GetValue<bool>("GoogleMaps:PlacesTextSearchAllowWildcardFieldMask")))
            throw new AppException(ExceptionEntity.InvalidRequest, "Wildcard field mask is not allowed.");

        var fields = resolved.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (fields.Length == 0 || fields.Any(field => field.Contains(' ')))
            throw new AppException(ExceptionEntity.InvalidRequest, "Field mask is invalid.");
        return string.Join(',', fields);
    }

    private static AppException CreateAppException(HttpStatusCode statusCode) => statusCode switch
    {
        HttpStatusCode.BadRequest => new AppException(ExceptionEntity.InvalidRequest, "Google Maps request is invalid."),
        HttpStatusCode.NotFound => new AppException(ExceptionEntity.ObjectNotFound, "Requested Google Maps resource was not found."),
        _ => new AppException(ExceptionEntity.ExternalServiceError, "Google Maps request failed.")
    };

    private static AppException CreateTextSearchAppException(HttpStatusCode statusCode, string responseBody)
    {
        var message = TryReadGoogleErrorMessage(responseBody);
        var detail = string.IsNullOrWhiteSpace(message) ? "Google Places search request failed." : $"Google Places search request failed. {message}";
        return statusCode switch
        {
            HttpStatusCode.BadRequest => new AppException(ExceptionEntity.InvalidRequest, detail),
            HttpStatusCode.NotFound => new AppException(ExceptionEntity.ObjectNotFound, detail),
            _ => new AppException(ExceptionEntity.ExternalServiceError, detail)
        };
    }

    private static string? TryReadGoogleErrorMessage(string responseBody)
    {
        if (string.IsNullOrWhiteSpace(responseBody)) return null;
        try
        {
            return JsonSerializer.Deserialize<PlacesTextSearchApiErrorModel>(responseBody)?.Error?.Message;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static string ResolveBaseUrl(string? configuredValue, string fallback) =>
        string.IsNullOrWhiteSpace(configuredValue) ? fallback : configuredValue.Trim().TrimEnd('/');

    private static string Truncate(string value, int maxLength) =>
        string.IsNullOrEmpty(value) || value.Length <= maxLength ? value : value[..maxLength];

    private static bool IsValidLatitude(double? value) => value.HasValue && double.IsFinite(value.Value) && value.Value is >= -90 and <= 90;
    private static bool IsValidLongitude(double? value) => value.HasValue && double.IsFinite(value.Value) && value.Value is >= -180 and <= 180;
}