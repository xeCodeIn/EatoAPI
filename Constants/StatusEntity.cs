public sealed record StatusData(int StatusId, string StatusName);

public static class AppStatus
{
    public static readonly StatusData ACTIVE = new(1, "Active");
    public static readonly StatusData PENDING_VERIFICATION = new(2, "Pending Verification");
    public static readonly StatusData DELETED = new(3, "Deleted");
    public static readonly StatusData INACTIVE = new(4, "Inactive");

}



