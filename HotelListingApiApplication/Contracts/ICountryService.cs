using HotelListingApiApplication.DTOs.Country;
using HotelListingApiCommon.Results;
using HotelListingApiCommon.Models.Paging;
using HotelListingApiApplication.DTOs.Hotel;

namespace HotelListingApiApplication.Contracts;
public interface ICountryService
{
    Task<Result<IEnumerable<GetCountriesDto>>> GetCountriesAsync();
    Task<Result<PagedResult<GetHotelDto>>> GetCountryHotelsAsync(int countryId, PaginationParameters paginationParameters);
    Task<Result<GetCountryDto?>> GetCountryAsync(int id, PaginationParameters paginationParameters);
    Task<Result> UpdateCountryAsync(int id, UpdateCountryDto countryDto);
    Task<Result<GetCountryDto>> CreateCountryAsync(CreateCountryDto countryDto);
    Task<Result> DeleteCountryAsync(int id);
    Task<bool> CountryExistsAsync(int id);
    Task<bool> CountryExistsAsync(string name);
}