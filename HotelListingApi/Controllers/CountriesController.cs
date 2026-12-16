using Microsoft.AspNetCore.Mvc;
using HotelListingApiDomain.Data;
using HotelListingApiApplication.DTOs.Country;
using HotelListingApiApplication.Contracts;
using HotelListingApiCommon.Constants;
using Microsoft.AspNetCore.Authorization;
using HotelListingApiCommon.Models.Paging;
using HotelListingApiCommon.Models.Filtering;
using Microsoft.AspNetCore.JsonPatch;

namespace HotelListingApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CountriesController : BaseApiController
{
    private readonly ICountryService countryService;

    public CountriesController(ICountryService countryService)
    {
        this.countryService = countryService;
    }
    // GET: api/Countries
    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<GetCountriesDto>>> GetCountries(
        [FromQuery] CountryFilterParameters? filters)
    {
        var result = await countryService.GetCountriesAsync(filters);
        return ToActionResult(result);
    }

    // GET: api/Countries/{id}/hotels
    [HttpGet("{countryId:int}/hotels")]
    [Authorize]
    public async Task<ActionResult<GetCountryHotelsDto>> GetCountries(
        int countryId,
        [FromQuery] PaginationParameters paginationParameters,
        [FromQuery] CountryFilterParameters filters)
    {
        var result = await countryService.GetCountryHotelsAsync(countryId, paginationParameters, filters);
        return ToActionResult(result);
    }

    // GET: api/Countries/5
    [HttpGet("{id}")]
    [Authorize(Roles = RoleNames.Administrator)]
    public async Task<ActionResult<GetCountryDto?>> GetCountry(int id)
    {
        var result = await countryService.GetCountryAsync(id);
        return ToActionResult(result);
    }

    // PUT: api/Countries/5
    [HttpPut("{id}")]
    [Authorize(Roles = RoleNames.Administrator)]
    public async Task<ActionResult> PutCountry(int id, UpdateCountryDto countryDto)
    {
        var result = await countryService.UpdateCountryAsync(id, countryDto);
        return ToActionResult(result);
    }

    [HttpPatch("{id}")]
    [Authorize(Roles = RoleNames.Administrator)]
    public async Task<ActionResult> PatchCountry(int id, JsonPatchDocument<UpdateCountryDto> patchDoc)
    {
        if (patchDoc == null)
        {
            return BadRequest("Patch document is required");
        }

        var result = await countryService.PatchCountryAsync(id, patchDoc);
        return ToActionResult(result);
    }

    // POST: api/Countries
    [HttpPost]
    [Authorize(Roles = RoleNames.Administrator)]
    public async Task<ActionResult<Country>> PostCountry(CreateCountryDto countryDto)
    {
        var result = await countryService.CreateCountryAsync(countryDto);
        if (!result.IsSuccess) return MapErrorsToResponse(result.Errors);
        return CreatedAtAction(nameof(GetCountry), new { id = result.Value!.CountryId }, result.Value);
    }

    // DELETE: api/Countries/5
    [HttpDelete("{id}")]
    [Authorize(Roles = RoleNames.Administrator)]
    public async Task<IActionResult> DeleteCountry(int id)
    {
        var result = await countryService.DeleteCountryAsync(id);
        return ToActionResult(result);
    }
}
