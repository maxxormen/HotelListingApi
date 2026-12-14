using HotelListingApiApplication.DTOs.Booking;
using HotelListingApiCommon.Results;
using HotelListingApiCommon.Models.Paging;
using HotelListingApiCommon.Models.Filtering;

namespace HotelListingApiApplication.Contracts;
public interface IBookingService
{
    Task<Result<PagedResult<GetBookingDto>>> GetBookingsForHotelAsync(int id, PaginationParameters paginationParameters, BookingFilterParameters filters);
    Task<Result<GetBookingDto>> CreateBookingAsync(CreateBookingDto bookingDto);
    Task<Result<GetBookingDto>> UpdateBookingAsync(int hotelId, int bookingId, UpdateBookingDto bookingDto);
    Task<Result> CancelBookingAsync(int hotelId, int bookingId);
    Task<Result> AdminCancelBookingAsync(int hotelId, int bookingId);
    Task<Result> AdminConfirmBookingAsync(int hotelId, int bookingId);
    Task<Result<PagedResult<GetBookingDto>>> GetUserBookingsForHotelAsync(int hotelId, PaginationParameters paginationParameters, BookingFilterParameters filters);
}