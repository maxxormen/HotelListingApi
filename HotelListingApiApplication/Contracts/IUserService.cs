using HotelListingApiApplication.DTOs.Auth;
using HotelListingApiCommon.Results;

namespace HotelListingApiApplication.Contracts;
public interface IUserService
{
    public string UserId { get; }
    Task<Result<RegisteredUserDto>> RegisterAsync(RegisterUserDto registerUserDto);
    Task<Result<string>> LoginAsync(LoginUserDto loginUserDto);

}