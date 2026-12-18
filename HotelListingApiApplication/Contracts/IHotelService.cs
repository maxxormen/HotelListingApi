using HotelListingApiApplication.DTOs.Hotel;
using HotelListingApiCommon.Results;
using HotelListingApiCommon.Models.Paging;
using HotelListingApiCommon.Models.Filtering;

namespace HotelListingApiApplication.Contracts;

public interface IHotelService
{
    Task<Result<PagedResult<GetHotelsDto>>> GetHotelsAsync(PaginationParameters paginationParameters, HotelFilterParameters? filterParameters = null);
    Task<Result<GetHotelDto?>> GetHotelAsync(int id);
    Task<Result> UpdateHotelAsync(int id, UpdateHotelDto hotelDto);
    Task<Result<GetHotelDto>> CreateHotelAsync(CreateHotelDto hotelDto);
    Task<Result> DeleteHotelAsync(int id);
    Task<bool> HotelExistsAsync(int id);
    Task<bool> HotelExistsAsync(string name, int countryId);
}