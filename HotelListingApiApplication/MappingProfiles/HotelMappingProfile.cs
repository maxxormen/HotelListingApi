using AutoMapper;
using HotelListingApiDomain.Data;
using HotelListingApiApplication.DTOs.Hotel;


namespace HotelListingApiApplication.MappingProfiles;

public class HotelMappingProfile : Profile
{
    public HotelMappingProfile()
    {
        CreateMap<Hotel, GetHotelDto>()
            .ForMember(dest => dest.Country,
            opt => opt.MapFrom(src => src.Country != null ? src.Country.Name : null));
        // possibly will need to map through CountryNameResolver
        CreateMap<Hotel, GetHotelSlimDto>();
        CreateMap<CreateHotelDto, Hotel>();
        CreateMap<UpdateHotelDto, Hotel>();
    }
}
