using osiedle_booking.BuildingBlocks;

namespace Business.Domain.Errors;

public static class BusinessErrors
{
    public static readonly Error NotFound =
        Error.NotFound("Business.NotFound", "Business not found");
    
    public static readonly Error AlreadyExists = Error.Conflict("Business.AlreadyExists", "Business already exists");
    
    public static readonly Error Archived =
        Error.Conflict("Business.Archived", "Business is archived, modification is not possible");

    public static readonly Error Forbidden =
        Error.Forbidden("Business.Forbidden", "You cannot manage this business");

    public static readonly Error InvalidDateRange =
        Error.Validation("Business.InvalidDateRange", "The end date must be on or after the start date");

    public static readonly Error InvalidCategory =
        Error.Validation("Business.InvalidCategory", "Invalid business category");
}