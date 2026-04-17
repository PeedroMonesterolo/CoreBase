using AutoMapper;

namespace CoreBase.Application.Mappings;

/// <summary>
/// AutoMapper configuration for Application layer
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User mappings
        CreateMap<Domain.Entities.User, DTOs.Auth.UserDto>()
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

        // Add more mappings here as needed
    }
}
