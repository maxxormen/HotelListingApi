using System.ComponentModel.DataAnnotations;
using HotelListingApiApplication.DTOs.Hotel;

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