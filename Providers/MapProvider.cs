using System.Text.Json;
using Eato.Api.AppException;
using Eato.Api.ExceptionEntities;
using Eato.Api.RequestModels;

public interface IMapProvider
{
    Task<JsonElement> GetCurrentWeather(double? latitude, double? longitude, CancellationToken cancellationToken = default);
    Task<JsonElement> ComputeRoutes(ComputeRoutesRequestModel requestModel, CancellationToken cancellationToken = default);
    Task<PlacesTextSearchResponseModel> SearchText(PlacesTextSearchRequestModel requestModel, CancellationToken cancellationToken = default);
    Task<JsonElement> SearchPlaces(string query, CancellationToken cancellationToken = default);
    Task<JsonElement> GetPlaceDetails(PlaceDetailsRequestModel requestModel, bool isPremiumUser, CancellationToken cancellationToken = default);
    Task<PlacePhotoGalleryPageModel> GetPlacePhotos(string placeId, int page = 1, int pageSize = 5, CancellationToken cancellationToken = default);
    Task<PlacePhotoMediaResultModel> GetPlacePhotoMedia(string photoResourceName, int? maxWidthPx, int? maxHeightPx, CancellationToken cancellationToken = default);
}

public class MapProvider : IMapProvider
{
    private const int MaxPageSize = 10;
    private const int DefaultPhotoMaxWidthPx = 1600;
    private readonly IMapProxy _mapProxy;

    public MapProvider(IMapProxy mapProxy)
    {
        _mapProxy = mapProxy;
    }

    public Task<JsonElement> GetCurrentWeather(double? latitude, double? longitude, CancellationToken cancellationToken = default)
    {
        if (!IsValidLatitude(latitude))
        {
            throw new AppException(ExceptionEntity.InvalidRequest, "Latitude must be between -90 and 90.");
        }

        if (!IsValidLongitude(longitude))
        {
            throw new AppException(ExceptionEntity.InvalidRequest, "Longitude must be between -180 and 180.");
        }

        return _mapProxy.GetCurrentWeather(latitude!.Value, longitude!.Value, cancellationToken);
    }

    public Task<JsonElement> ComputeRoutes(ComputeRoutesRequestModel requestModel, CancellationToken cancellationToken = default)
    {
        if (requestModel is null || requestModel.Origin.ValueKind != JsonValueKind.Object || requestModel.Destination.ValueKind != JsonValueKind.Object)
        {
            throw new AppException(ExceptionEntity.InvalidRequest, "A route request with origin and destination is required.");
        }

        if (requestModel.Intermediates?.Any(point => point.ValueKind != JsonValueKind.Object) == true)
        {
            throw new AppException(ExceptionEntity.InvalidRequest, "Each intermediate must be a valid object.");
        }

        return _mapProxy.ComputeRoutes(requestModel, cancellationToken);
    }

    public Task<PlacesTextSearchResponseModel> SearchText(PlacesTextSearchRequestModel requestModel, CancellationToken cancellationToken = default)
    {
        if (requestModel is null || string.IsNullOrWhiteSpace(requestModel.TextQuery))
        {
            throw new AppException(ExceptionEntity.InvalidRequest, "textQuery is required.");
        }

        return _mapProxy.SearchText(requestModel, cancellationToken);
    }

    public Task<JsonElement> SearchPlaces(string query, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            throw new AppException(ExceptionEntity.InvalidRequest, "Query cannot be empty.");
        }

        return _mapProxy.SearchPlaces(query.Trim(), cancellationToken);
    }

    public Task<JsonElement> GetPlaceDetails(PlaceDetailsRequestModel requestModel, bool isPremiumUser, CancellationToken cancellationToken = default)
    {
        if (requestModel is null || string.IsNullOrWhiteSpace(requestModel.PlaceId))
        {
            throw new AppException(ExceptionEntity.InvalidRequest, "Place id cannot be empty.");
        }

        requestModel.PlaceId = requestModel.PlaceId.Trim();
        return _mapProxy.GetPlaceDetails(requestModel, isPremiumUser, cancellationToken);
    }

    public async Task<PlacePhotoGalleryPageModel> GetPlacePhotos(string placeId, int page = 1, int pageSize = 5, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(placeId))
        {
            throw new AppException(ExceptionEntity.InvalidRequest, "Place id cannot be empty.");
        }

        if (page < 1 || pageSize < 1)
        {
            throw new AppException(ExceptionEntity.InvalidRequest, "Page and page size must be greater than or equal to 1.");
        }

        var safePageSize = Math.Min(pageSize, MaxPageSize);
        var placeDetails = await _mapProxy.GetPlaceDetailPhotos(placeId.Trim(), cancellationToken);
        var photos = ExtractPhotos(placeDetails);
        var totalImages = photos.Count;
        var totalPages = totalImages == 0 ? 0 : (int)Math.Ceiling(totalImages / (double)safePageSize);

        if ((totalImages == 0 && page > 1) || (totalImages > 0 && page > totalPages))
        {
            throw new AppException(ExceptionEntity.InvalidRequest, "Requested page is beyond available photos.");
        }

        return new PlacePhotoGalleryPageModel
        {
            PlaceId = placeId.Trim(),
            TotalImages = totalImages,
            Page = page,
            PageSize = safePageSize,
            TotalPages = totalPages,
            HasNextPage = totalImages > 0 && page < totalPages,
            HasPreviousPage = page > 1,
            Photos = photos.Skip((page - 1) * safePageSize).Take(safePageSize).ToList()
        };
    }

    public Task<PlacePhotoMediaResultModel> GetPlacePhotoMedia(string photoResourceName, int? maxWidthPx, int? maxHeightPx, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(photoResourceName))
        {
            throw new AppException(ExceptionEntity.InvalidRequest, "Photo resource name cannot be empty.");
        }

        if (maxWidthPx is < 1 || maxHeightPx is < 1)
        {
            throw new AppException(ExceptionEntity.InvalidRequest, "Photo dimensions must be greater than or equal to 1.");
        }

        var normalizedName = NormalizePhotoResourceName(photoResourceName);
        if (!normalizedName.StartsWith("places/", StringComparison.OrdinalIgnoreCase) ||
            !normalizedName.Contains("/photos/", StringComparison.OrdinalIgnoreCase) ||
            normalizedName.Contains("..", StringComparison.Ordinal))
        {
            throw new AppException(ExceptionEntity.InvalidRequest, "Photo resource name is invalid.");
        }

        if (!maxWidthPx.HasValue && !maxHeightPx.HasValue)
        {
            maxWidthPx = DefaultPhotoMaxWidthPx;
        }

        return _mapProxy.GetPlacePhotoMedia(normalizedName, maxWidthPx, maxHeightPx, cancellationToken);
    }

    private static List<PlacePhotoResourceModel> ExtractPhotos(JsonElement placeDetails)
    {
        var photos = new List<PlacePhotoResourceModel>();
        if (!placeDetails.TryGetProperty("photos", out var photosElement) || photosElement.ValueKind != JsonValueKind.Array)
        {
            return photos;
        }

        foreach (var photoElement in photosElement.EnumerateArray())
        {
            if (photoElement.ValueKind != JsonValueKind.Object ||
                !photoElement.TryGetProperty("name", out var nameElement) ||
                nameElement.ValueKind != JsonValueKind.String ||
                string.IsNullOrWhiteSpace(nameElement.GetString()))
            {
                continue;
            }

            photos.Add(new PlacePhotoResourceModel
            {
                Name = nameElement.GetString()!,
                Width = TryGetIntValue(photoElement, "widthPx"),
                Height = TryGetIntValue(photoElement, "heightPx")
            });
        }

        return photos;
    }

    private static int? TryGetIntValue(JsonElement element, string propertyName)
    {
        return element.TryGetProperty(propertyName, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var result)
            ? result
            : null;
    }

    private static string NormalizePhotoResourceName(string name)
    {
        try
        {
            return Uri.UnescapeDataString(name.Trim()).TrimStart('/');
        }
        catch (UriFormatException)
        {
            throw new AppException(ExceptionEntity.InvalidRequest, "Photo resource name is invalid.");
        }
    }

    private static bool IsValidLatitude(double? value) => value.HasValue && double.IsFinite(value.Value) && value.Value is >= -90 and <= 90;
    private static bool IsValidLongitude(double? value) => value.HasValue && double.IsFinite(value.Value) && value.Value is >= -180 and <= 180;
}