using AutoMapper;
using HotelListingApiDomain.Data;
using HotelListingApiApplication.DTOs.Auth;


namespace HotelListingApiApplication.MappingProfiles;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<ApplicationUser, RegisteredUserDto>();
        CreateMap<RegisterUserDto, ApplicationUser>()
    .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email));
        CreateMap<LoginUserDto, ApplicationUser>().ReverseMap();
    }
}