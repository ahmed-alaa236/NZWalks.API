
using AutoMapper;
using NZWalks.API.Models.Domain;
using NZWalks.API.DTOS.Regions;

namespace NZWalks.API.Mapping;

public class AutoMapperProfiles : Profile
{
    public AutoMapperProfiles()
    {
        CreateMap<Region, RegionDto>();
        CreateMap<AddRegionRequestDto, Region>();

        CreateMap<UpdateRegionRequestDto, Region>();
    }
}
