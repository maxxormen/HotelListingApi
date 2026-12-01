using HotelListingApiApplication.Contracts;
using HotelListingApiDomain.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelListingApiApplication.Services;

public class ApiKeyValidatorService(HotelListingDbContext context) : IApiKeyValidatorService
{
    public async Task<bool> IsValidAsync(string apiKey, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(apiKey)) return false;

        var apiKeyEntity = await context.ApiKeys
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Key == apiKey, ct);

        if (apiKeyEntity is null) return false;
        return apiKeyEntity.IsActive;
    }
}