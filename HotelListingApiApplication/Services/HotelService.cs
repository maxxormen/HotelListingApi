using Microsoft.EntityFrameworkCore;
using AutoMapper;

using HotelListingApiDomain.Data;
using HotelListingApiApplication.Contracts;
using HotelListingApiCommon.Constants;
using HotelListingApiApplication.DTOs.Hotel;
using AutoMapper.QueryableExtensions;
using HotelListingApiCommon.Results;
using HotelListingApiCommon.Models.Paging;
using HotelListingApiCommon.Models.Paging.Extensions;
using HotelListingApiCommon.Models.Filtering;

namespace HotelListingApiApplication.Services;

public class HotelService(HotelListingDbContext context, IMapper mapper) : IHotelService
{
    public async Task<Result<PagedResult<GetHotelsDto>>> GetHotelsAsync(
        PaginationParameters paginationParameters, HotelFilterParameters? filters)
    {
        var query = context.Hotels.AsQueryable();
        
        if (filters != null)
        {
            if (filters.CountryId.HasValue)
            {
                query = query.Where(h => h.CountryId == filters.CountryId);
            }

            if (filters.MinRating.HasValue)
            {
                query = query.Where(h => h.Rating >= filters.MinRating);
            }

            if (filters.MaxRating.HasValue)
            {
                query = query.Where(h => h.Rating <= filters.MaxRating);
            }

            if (filters.MinPrice.HasValue)
            {
                query = query.Where(h => h.PerNightRate >= filters.MinPrice);
            }

            if (filters.MaxPrice.HasValue)
            {
                query = query.Where(h => h.PerNightRate <= filters.MaxPrice);
            }

            if (!string.IsNullOrWhiteSpace(filters.Location))
            {
                query = query.Where(h => h.Address.Contains(filters.Location));
            }

            if (!string.IsNullOrWhiteSpace(filters.Search))
            {
                query = query.Where(h => h.Name.Contains(filters.Search)
                    || h.Address.Contains(filters.Search));
            }

            query = filters.SortBy?.ToLower() switch
            {
                "name" => filters.IsSortDescending ? query.OrderByDescending(h => h.Name) : query.OrderBy(h => h.Name),
                "rating" => filters.IsSortDescending ? query.OrderByDescending(h => h.Rating) : query.OrderBy(h => h.Rating),
                "price" => filters.IsSortDescending ? query.OrderByDescending(h => h.PerNightRate) : query.OrderBy(h => h.PerNightRate),
                _ => query.OrderBy(h => h.Name)
            };
        }

        var hotels = await query
            .Include(h => h.Country)
            .Select(h => new GetHotelsDto(
                h.Id,
                h.Name,
                h.Address,
                h.Rating,
                h.CountryId
            ))
            .ToPagedResultAsync(paginationParameters);

        return Result<PagedResult<GetHotelsDto>>.Success(hotels);
    }

    public async Task<Result<GetHotelDto?>> GetHotelAsync(int id)
    {
        try
        {
            var hotel = await context.Hotels
                .Where(h => h.Id == id)
                .Include(h => h.Country)
                .ProjectTo<GetHotelDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
            
            if (hotel is null)
            {
                return Result<GetHotelDto?>.NotFound();
            }

            return Result<GetHotelDto?>.Success(hotel);
        }
        catch (Exception ex)
        {
            return Result<GetHotelDto?>.Failure(new Error("Error", ex.Message));
        }
        
    }

    public async Task<Result> UpdateHotelAsync(int id, UpdateHotelDto hotelDto)
    {
        try
        {
            var hotel = await context.Hotels.FindAsync(id);
            if (hotel == null)
            {
                return Result.NotFound(new Error(ErrorCodes.NotFound, $"Hotel '{id}' not found"));
            }

            // Update the tracked entity in place
            mapper.Map(hotelDto, hotel);
            await context.SaveChangesAsync();

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("Error", ex.Message));
        }
    }

    public async Task<Result<GetHotelDto>> CreateHotelAsync(CreateHotelDto hotelDto)
    {
        try
        {
            var exists = await HotelExistsAsync(hotelDto.Name);
            if(exists)
            {
                return Result<GetHotelDto>.BadRequest(new Error(ErrorCodes.Duplicate, $"Hotel '{hotelDto.Name}' already exists"));
            }
            var hotel = mapper.Map<Hotel>(hotelDto);
            context.Hotels.Add(hotel);

            await context.SaveChangesAsync();

            var returnHotel = mapper.Map<GetHotelDto>(hotel);

            return Result<GetHotelDto>.Success(returnHotel);
        }
        catch (Exception ex)
        {
            return Result<GetHotelDto>.Failure(new Error("Error", ex.Message));
        }
        
    }

    public async Task<Result> DeleteHotelAsync(int id)
    {
        try
        {
            var hotel = await context.Hotels.FindAsync(id);
            if (hotel is null)
            {
                return Result.NotFound(new Error(ErrorCodes.NotFound, $"Hotel '{id}' could not be found"));
            }
            await context.Hotels
                .Where(h => h.Id == id)
                .ExecuteDeleteAsync();
            await context.SaveChangesAsync();

            return Result.Success();    
        } 
        catch (Exception ex)
        {
            return Result.Failure(new Error("Error", ex.ToString()));
        }
    }

    public async Task<bool> HotelExistsAsync(int id)
    {
        return await context.Hotels.AnyAsync(h => h.Id == id);
    }

    public async Task<bool> HotelExistsAsync(string name)
    {
        return await context.Hotels.AnyAsync(h => h.Name == name);
    }
}