using Microsoft.AspNetCore.Mvc;
using HotelListingApiApplication.DTOs.Hotel;
using HotelListingApiApplication.Contracts;
using HotelListingApiCommon.Models.Paging;
using HotelListingApiCommon.Models.Filtering;

namespace HotelListingApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HotelsController : BaseApiController
{
    private readonly IHotelService hotelService;

    public HotelsController(IHotelService hotelService)
    {
        this.hotelService = hotelService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<GetHotelsDto>>> GetHotels(
        [FromQuery] PaginationParameters paginationParameters,
        [FromQuery] HotelFilterParameters? filters)
    {
        var result = await hotelService.GetHotelsAsync(paginationParameters, filters);
        return ToActionResult(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetHotelDto?>> GetHotel(int id)
    {
        var result = await hotelService.GetHotelAsync(id);
        return ToActionResult(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutHotel(int id, UpdateHotelDto hotelDto)
    {
        var result = await hotelService.UpdateHotelAsync(id, hotelDto);
        return ToActionResult(result);
    }

    [HttpPost]
    public async Task<ActionResult<GetHotelDto>> PostHotel(CreateHotelDto hotelDto)
    {
        var result = await hotelService.CreateHotelAsync(hotelDto);
        if (!result.IsSuccess) return MapErrorsToResponse(result.Errors);

        return CreatedAtAction(nameof(GetHotel), new { id = result.Value!.Id }, result.Value);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHotel(int id)
    {
        var result = await hotelService.DeleteHotelAsync(id);
        return ToActionResult(result);
    }
}
