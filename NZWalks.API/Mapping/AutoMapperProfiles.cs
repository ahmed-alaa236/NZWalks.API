
using AutoMapper;
using NZWalks.API.DTOS.Difficulty;
using NZWalks.API.DTOS.Waik;
using NZWalks.API.DTOS.WaikDtos;
using NZWalks.API.Models.Domain;
using NZWalks.API.DTOS.Regions;

namespace NZWalks.API.Mapping;

public class AutoMapperProfiles : Profile
{
    public AutoMapperProfiles()
    {
        CreateMap<Region, RegionDto>().ReverseMap();
        CreateMap<AddRegionRequestDto, Region>().ReverseMap();
        CreateMap<UpdateRegionRequestDto, Region>().ReverseMap();


        //walk mapping
        CreateMap<Walk, WalkDto>().ReverseMap();



        CreateMap<AddWalkRequestDto, Walk>().ReverseMap();
        CreateMap<Difficulty, DifficultyDto>().ReverseMap();
        CreateMap<UpdateWalkRequestDto, Walk>().ReverseMap();
    }
}
