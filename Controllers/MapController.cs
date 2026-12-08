using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Eato.Api.RequestModels;
using Eato.Api.Enums;
using Eato.Api.Services.Auth;
using Eato.Api.SharedLib;

[Route("api/v1/map")]
public class MapController : ControllerBase
{
    private readonly IMapProvider _mapProvider;
    private readonly ICurrentUserService _currentUserService;

    public MapController(IMapProvider mapProvider, ICurrentUserService currentUserService)
    {
        _mapProvider = mapProvider;
        _currentUserService = currentUserService;
    }

    [HttpGet("ping")]
    [AllowAnonymous]
    public IActionResult Ping() => Ok("Pong");

    [HttpGet("weather/current")]
    public async Task<ApiResponse<JsonElement>> GetCurrentWeather([FromQuery] double? latitude, [FromQuery] double? longitude, CancellationToken cancellationToken)
    {
        if (!IsUserAuthenticated) return UnauthorizedJsonResponse();
        return new ApiResponse<JsonElement>(await _mapProvider.GetCurrentWeather(latitude, longitude, cancellationToken));
    }

    [HttpPost("routes")]
    public async Task<ApiResponse<JsonElement>> ComputeRoutes([FromBody] ComputeRoutesRequestModel requestModel, CancellationToken cancellationToken)
    {
        if (!IsUserAuthenticated) return UnauthorizedJsonResponse();
        return new ApiResponse<JsonElement>(await _mapProvider.ComputeRoutes(requestModel, cancellationToken));
    }

    [HttpGet("places/search")]
    public async Task<ApiResponse<JsonElement>> SearchPlaces([FromQuery] string query, CancellationToken cancellationToken)
    {
        if (!IsUserAuthenticated) return UnauthorizedJsonResponse();
        return new ApiResponse<JsonElement>(await _mapProvider.SearchPlaces(query, cancellationToken));
    }

    [HttpPost("places/text-search")]
    public async Task<ApiResponse<PlacesTextSearchResponseModel>> SearchTextPlaces([FromBody] PlacesTextSearchRequestModel requestModel, CancellationToken cancellationToken)
    {
        if (!IsUserAuthenticated) return UnauthorizedResponse<PlacesTextSearchResponseModel>();
        return new ApiResponse<PlacesTextSearchResponseModel>(await _mapProvider.SearchText(requestModel, cancellationToken));
    }

    [HttpPost("places/details")]
    public async Task<ApiResponse<JsonElement>> GetPlaceDetails([FromBody] PlaceDetailsRequestModel requestModel, CancellationToken cancellationToken)
    {
        if (!IsUserAuthenticated) return UnauthorizedJsonResponse();
        var isPremiumUser = _currentUserService.SubscriptionLevel == SubscriptionLevelEnum.Premium;
        var place = await _mapProvider.GetPlaceDetails(requestModel, isPremiumUser, cancellationToken);
        var response = BuildPlaceDetailsResponse(place, requestModel.GetFullPhotos && isPremiumUser);
        return new ApiResponse<JsonElement>(response);
    }

    [HttpGet("places/{placeId}/photos")]
    public async Task<ApiResponse<PlacePhotosResponseModel>> GetPlacePhotos(
        [FromRoute] string placeId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 5,
        CancellationToken cancellationToken = default)
    {
        if (!IsUserAuthenticated) return UnauthorizedResponse<PlacePhotosResponseModel>();
        var photoPage = await _mapProvider.GetPlacePhotos(placeId, page, pageSize, cancellationToken);
        var response = new PlacePhotosResponseModel
        {
            PlaceId = photoPage.PlaceId,
            TotalImages = photoPage.TotalImages,
            Page = photoPage.Page,
            PageSize = photoPage.PageSize,
            TotalPages = photoPage.TotalPages,
            HasNextPage = photoPage.HasNextPage,
            HasPreviousPage = photoPage.HasPreviousPage,
            Images = photoPage.Photos.Select(photo => new PlaceImageResponseModel
            {
                Url = BuildPhotoProxyUrl(photo.Name),
                Width = photo.Width,
                Height = photo.Height
            }).ToList()
        };
        return new ApiResponse<PlacePhotosResponseModel>(response);
    }

    [HttpGet("places/photo")]
    public async Task<IActionResult> GetPlacePhoto(
        [FromQuery] string name,
        [FromQuery] int? maxWidthPx = null,
        [FromQuery] int? maxHeightPx = null,
        CancellationToken cancellationToken = default)
    {
        if (!IsUserAuthenticated)
        {
            return Unauthorized(UnauthorizedJsonResponse());
        }

        var photo = await _mapProvider.GetPlacePhotoMedia(name, maxWidthPx, maxHeightPx, cancellationToken);
        return File(photo.Content, photo.ContentType);
    }

    private bool IsUserAuthenticated => _currentUserService.IsAuthenticated && _currentUserService.UserId.HasValue;

    private static ApiResponse<JsonElement> UnauthorizedJsonResponse()
    {
        using var document = JsonDocument.Parse("null");
        return new ApiResponse<JsonElement>(document.RootElement.Clone(), "User is not authorized.")
        {
            IsSuccess = false
        };
    }

    private static ApiResponse<T> UnauthorizedResponse<T>() => new(default, "User is not authorized.")
    {
        IsSuccess = false
    };

    private string BuildPhotoProxyUrl(string photoResourceName)
    {
        var encodedName = Uri.EscapeDataString(photoResourceName);
        var pathBase = Request.PathBase.HasValue ? Request.PathBase.Value : string.Empty;
        return $"{Request.Scheme}://{Request.Host}{pathBase}/api/v1/map/places/photo?name={encodedName}";
    }

    private static JsonElement BuildPlaceDetailsResponse(JsonElement place, bool keepPhotos)
    {
        if (place.ValueKind != JsonValueKind.Object || JsonNode.Parse(place.GetRawText()) is not JsonObject placeObject)
        {
            return place;
        }

        var firstPhoto = TryGetFirstPhoto(place);
        var image = firstPhoto is null
            ? null
            : JsonSerializer.SerializeToNode(new
            {
                name = Uri.EscapeDataString(firstPhoto.Name),
                width = firstPhoto.Width,
                height = firstPhoto.Height
            });

        if (!keepPhotos) placeObject.Remove("photos");
        placeObject["image"] = image;
        return JsonSerializer.SerializeToElement(placeObject);
    }

    private static PlacePhotoResourceModel? TryGetFirstPhoto(JsonElement place)
    {
        if (!place.TryGetProperty("photos", out var photos) || photos.ValueKind != JsonValueKind.Array)
        {
            return null;
        }

        foreach (var photo in photos.EnumerateArray())
        {
            if (photo.ValueKind != JsonValueKind.Object ||
                !photo.TryGetProperty("name", out var name) ||
                name.ValueKind != JsonValueKind.String ||
                string.IsNullOrWhiteSpace(name.GetString()))
            {
                continue;
            }

            return new PlacePhotoResourceModel
            {
                Name = name.GetString()!,
                Width = TryGetIntValue(photo, "widthPx"),
                Height = TryGetIntValue(photo, "heightPx")
            };
        }

        return null;
    }

    private static int? TryGetIntValue(JsonElement element, string propertyName)
    {
        return element.TryGetProperty(propertyName, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var result)
            ? result
            : null;
    }
}