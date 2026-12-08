public class PlaceImageResponseModel
{
    public string Url { get; set; } = string.Empty;
    public int? Width { get; set; }
    public int? Height { get; set; }
}

public class PlacePhotosResponseModel
{
    public string PlaceId { get; set; } = string.Empty;
    public int TotalImages { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public bool HasNextPage { get; set; }
    public bool HasPreviousPage { get; set; }
    public List<PlaceImageResponseModel> Images { get; set; } = new();
}

public class PlacePhotoResourceModel
{
    public string Name { get; set; } = string.Empty;
    public int? Width { get; set; }
    public int? Height { get; set; }
}

public class PlacePhotoGalleryPageModel
{
    public string PlaceId { get; set; } = string.Empty;
    public int TotalImages { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public bool HasNextPage { get; set; }
    public bool HasPreviousPage { get; set; }
    public List<PlacePhotoResourceModel> Photos { get; set; } = new();
}

public class PlacePhotoMediaResultModel
{
    public byte[] Content { get; set; } = Array.Empty<byte>();
    public string ContentType { get; set; } = "application/octet-stream";
}