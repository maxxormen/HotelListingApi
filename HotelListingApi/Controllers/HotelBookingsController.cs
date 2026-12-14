using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HotelListingApi.AuthorizationFilters;
using HotelListingApiApplication.Contracts;
using HotelListingApiApplication.DTOs.Booking;
using HotelListingApiCommon.Models.Paging;
using HotelListingApiCommon.Models.Filtering;

namespace HotelListingApi.Controllers;

[Authorize]
[ApiController]
[Route("api/hotels/{hotelId:int}/bookings")]
public class HotelBookingsController(IBookingService bookingService) : BaseApiController
{
    [HttpGet("admin")]
    [HotelOrSystemAdmin]
    public async Task<ActionResult<PagedResult<GetBookingDto>>> GetBookings(
        [FromRoute] int hotelId,
        [FromQuery] PaginationParameters paginationParameters,
        [FromQuery] BookingFilterParameters filters)
    {
        var result = await bookingService.GetBookingsForHotelAsync(hotelId, paginationParameters, filters);
        return ToActionResult(result);
    }

    [HttpGet]
    [HotelOrSystemAdmin]
    public async Task<ActionResult<PagedResult<GetBookingDto>>> GetUserBooking(
        [FromRoute] int hotelId,
        [FromQuery] PaginationParameters paginationParameters,
        [FromQuery] BookingFilterParameters filters)
    {
        var result = await bookingService.GetUserBookingsForHotelAsync(hotelId, paginationParameters, filters);
        return ToActionResult(result);
    }

    [HttpPost]
    public async Task<ActionResult<GetBookingDto>> CreateBooking([FromRoute] int hotelId, 
        [FromBody] CreateBookingDto bookingDto)
    {
        var result = await bookingService.CreateBookingAsync(bookingDto);
        return ToActionResult(result);
    }

    [HttpPut("{bookingId:int}")]
    public async Task<ActionResult<GetBookingDto>> UpdateBooking(
        [FromRoute] int hotelId, 
        [FromRoute] int bookingId, 
        UpdateBookingDto bookingDto)
    {
        var result = await bookingService.UpdateBookingAsync(hotelId, bookingId, bookingDto);
        return ToActionResult(result);
    }

    [HttpPut("{bookingId:int}/cancel")]
    public async Task<IActionResult> CancelBooking([FromRoute] int hotelId, [FromRoute] int bookingId)
    {
        var result = await bookingService.CancelBookingAsync(hotelId, bookingId);
        return ToActionResult(result);
    }

    [HotelOrSystemAdmin]
    [HttpPut("{bookingId:int}/admin/cancel")]
    public async Task<IActionResult> AdminCancelBooking([FromRoute] int hotelId, [FromRoute] int bookingId)
    {
        var result = await bookingService.AdminCancelBookingAsync(hotelId, bookingId);
        return ToActionResult(result);
    }

    [HotelOrSystemAdmin]
    [HttpPut("{bookingId:int}/admin/confirm")]
    public async Task<IActionResult> AdminConfirmBooking([FromRoute] int hotelId, [FromRoute] int bookingId)
    {
        var result = await bookingService.AdminConfirmBookingAsync(hotelId, bookingId);
        return ToActionResult(result);
    }
}