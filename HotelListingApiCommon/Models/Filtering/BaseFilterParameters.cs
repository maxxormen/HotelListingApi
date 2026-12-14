using HotelListingApiCommon.Enums;

namespace HotelListingApiCommon.Models.Filtering;

public abstract class BaseFilterParameters
{
    public string? Search { get; set; }
    public string? SortBy { get; set; }
    public bool IsSortDescending { get; set; } = false;
}

public class HotelFilterParameters : BaseFilterParameters
{
    public int? CountryId { get; set; }
    public double? MinRating { get; set; }
    public double? MaxRating { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? Location { get; set; }
}

public class BookingFilterParameters : BaseFilterParameters
{
    public BookingStatus? Status { get; set; }
    public DateOnly? CheckInFrom { get; set; }
    public DateOnly? CheckInTo { get; set; }
    public DateOnly? CheckOutFrom { get; set; }
    public DateOnly? CheckOutTo { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? MinGuests { get; set; }
    public int? MaxGuests { get; set; }
    public DateTime? CreatedAfter { get; set; }
    public DateTime? CreatedBefore { get; set; }
}

public class CountryFilterParameters : BaseFilterParameters
{
    public string? CountryName { get; set; }
    public bool? HasHotels { get; set; }
}