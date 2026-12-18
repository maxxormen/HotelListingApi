using Microsoft.EntityFrameworkCore;
using HotelListingApiDomain.Data;
using HotelListingApiApplication.DTOs.Country;
using HotelListingApiApplication.DTOs.Hotel;
using HotelListingApiApplication.Contracts;
using HotelListingApiCommon.Constants;
using HotelListingApiCommon.Results;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using HotelListingApiCommon.Models.Paging;
using HotelListingApiCommon.Models.Paging.Extensions;
using HotelListingApiCommon.Models.Filtering;
using Microsoft.AspNetCore.JsonPatch;

namespace HotelListingApiApplication.Services;

public class CountryService(HotelListingDbContext context, IMapper mapper) : ICountryService
{
    public async Task<Result<IEnumerable<GetCountriesDto>>> GetCountriesAsync(CountryFilterParameters? filters)
    {
        var query = context.Countries.AsQueryable();

        if (filters != null)
        {
            if (!string.IsNullOrWhiteSpace(filters.Search))
            {
                var term = filters.Search.ToLower().Trim();
                query = query.Where(c => EF.Functions.Like(c.Name.ToLower(), $"%{term}%") 
                    || EF.Functions.Like(c.ShortName.ToLower(), $"%{term}%"));
            }
        }

        var countries = await query
            .AsNoTracking()
            .Select(c => new GetCountriesDto(c.CountryId, c.Name, c.ShortName))
            .ToListAsync();

        return Result<IEnumerable<GetCountriesDto>>.Success(countries);
    }

    public async Task<Result<GetCountryHotelsDto>> GetCountryHotelsAsync(int countryId, PaginationParameters paginationParameters, CountryFilterParameters filters)
    {
        var exists = await CountryExistsAsync(countryId);
        if (!exists)
        {
            return Result<GetCountryHotelsDto>.Failure(
                new Error(ErrorCodes.NotFound, $"Country '{countryId}' could not be found")
            );
        }

        var countryName = await context.Countries
            .Where(c => c.CountryId == countryId)
            .Select(c => c.Name)
            .SingleAsync();

        var hotelsQuery = context.Hotels
            .Where(h => h.CountryId == countryId)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var term = filters.Search.ToLower().Trim();
            hotelsQuery = hotelsQuery.Where(h => EF.Functions.Like(h.Name.ToLower(), $"%{term}%"));
        }

        hotelsQuery = filters.SortBy?.ToLower() switch
        {
            "name" => filters.IsSortDescending ? hotelsQuery.OrderByDescending(h => h.Name) : hotelsQuery.OrderBy(h => h.Name),
            "rating" => filters.IsSortDescending ? hotelsQuery.OrderByDescending(h => h.Rating) : hotelsQuery.OrderBy(h => h.Rating),
            _ => hotelsQuery.OrderBy(h => h.Name)
        };

        var pagedHotels = await hotelsQuery
            .ProjectTo<GetHotelSlimDto>(mapper.ConfigurationProvider)
            .ToPagedResultAsync(paginationParameters);

        var result = new GetCountryHotelsDto
        {
            CountryId = countryId,
            Name = countryName,
            Hotels = pagedHotels
        };

        return Result<GetCountryHotelsDto>.Success(result);
    }

    public async Task<Result<GetCountryDto?>> GetCountryAsync(int id)
    {
        try
        {
            var exists = await CountryExistsAsync(id);
            if (!exists)
            {
                return Result<GetCountryDto?>.NotFound();
            }

            var country = await context.Countries
                .AsNoTracking()
                .Where(c => c.CountryId == id)
                .Include(c => c.Hotels)
                .ProjectTo<GetCountryDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            return Result<GetCountryDto?>.Success(country);
        }
        catch (Exception ex)
        {
            return Result<GetCountryDto?>.Failure(new Error("Error", ex.Message));
        }
    }

    public async Task<Result> UpdateCountryAsync(int id, UpdateCountryDto countryDto)
    {
        try
        {
            var country = await context.Countries.FindAsync(id);

            if (country == null)
            {
                return Result.NotFound(new Error(ErrorCodes.NotFound, $"Country '{id}' could not be found"));
            }

            mapper.Map(countryDto, country);
            await context.SaveChangesAsync();

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("Error", ex.Message));
        }
    }

    public async Task<Result<GetCountryDto>> CreateCountryAsync(CreateCountryDto countryDto)
    {
        try
        {
            var exists = await CountryExistsAsync(countryDto.Name);
            if (exists)
            {
                return Result<GetCountryDto>.Failure(new Error(ErrorCodes.Conflict, "A country with the same name already exists."));
            }

            var country = mapper.Map<Country>(countryDto);

            context.Countries.Add(country);
            await context.SaveChangesAsync();

            var resultCountry = mapper.Map<GetCountryDto>(country);

            return Result<GetCountryDto>.Success(resultCountry);    
        } 
        catch (Exception ex)
        {
            return Result<GetCountryDto>.Failure(new Error("CreateCountryError", ex.Message));
        }
    }

    public async Task<Result> DeleteCountryAsync(int id)
    {
        try
        {
            var country = await context.Countries.FindAsync(id);
            if (country is null)
            {
                return Result.NotFound(new Error(ErrorCodes.NotFound, $"Country '{id}' could not be found"));
            }
            await context.Countries
                .Where(q => q.CountryId == id)
                .ExecuteDeleteAsync();
                
            return Result.Success();            
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("Error", ex.ToString()));
        }
    }

    public async Task<bool> CountryExistsAsync(int id)
    {
        return await context.Countries.AsNoTracking().AnyAsync(e => e.CountryId == id);
    }

    public async Task<bool> CountryExistsAsync(string name)
    {
        return await context.Countries.AsNoTracking()
            .AnyAsync(e => e.Name.ToLower().Trim() == name.ToLower().Trim());
    }

    public async Task<Result> PatchCountryAsync(int id, JsonPatchDocument<UpdateCountryDto> patchDoc)
    {
        var country = await context.Countries.FindAsync(id);
        if (country == null)
        {
            return Result.NotFound(new Error(ErrorCodes.NotFound, $"Country '{id}' could not be found"));
        }

        var countryToPatch = mapper.Map<UpdateCountryDto>(country);
        patchDoc.ApplyTo(countryToPatch);

        if (countryToPatch.CountryId != id)
        {
            return Result.BadRequest(new Error(ErrorCodes.Validation, $"Cannot modify the id field"));
        }

        var normalizedName = countryToPatch.Name.ToLower().Trim();
        var duplicateExists = await context.Countries
            .AsNoTracking().AnyAsync(c => c.Name.ToLower().Trim() == normalizedName && c.CountryId != id);
        
        if (duplicateExists)
        {
            return Result.Failure(new Error(ErrorCodes.Conflict, "A country with the same name already exists."));
        }

        mapper.Map(countryToPatch, country);
        await context.SaveChangesAsync();

        return Result.Success();
    }
}