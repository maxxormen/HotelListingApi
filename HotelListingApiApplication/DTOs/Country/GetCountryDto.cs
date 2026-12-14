using System.ComponentModel.DataAnnotations;
using HotelListingApiApplication.DTOs.Hotel;
using HotelListingApiCommon.Models.Paging;

namespace HotelListingApiApplication.DTOs.Country;
public record GetCountriesDto(
    int CountryId,
    string Name, 
    string ShortName
);

public record GetCountryDto(
    int CountryId,
    string Name, 
    string ShortName,
    List<GetHotelSlimDto> Hotels
);

public class GetCountryHotelsDto
{
    public int CountryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public PagedResult<GetHotelSlimDto> Hotels { get; set; } = new();
}