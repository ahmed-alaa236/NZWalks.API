using Microsoft.AspNetCore.Mvc;
using NZWalks.API.DTOS.Waik;
using NZWalks.API.DTOS.WaikDtos;
using NZWalks.API.Models.Domain;
using NZWalks.API.Repositories.RegionRepository;
using AutoMapper;
using NZWalks.API.Repositories.WaikRepository;

namespace NZWalks.API.Controllers;

[ApiController]
[Route("api/[controller]")]


//Primary Constructor 
public class WalksController(
    IWalkRepository walkRepository, IMapper mapper
) : ControllerBase //USING REPOSITORY PATTERN AND AUTOMAPPER

{
    //private readonly IWalkRepository _walkRepository = walkRepository;
    //private readonly IMapper _mapper = mapper;









    // POST: /api/walks
    [HttpPost]

    public async Task<IActionResult> Create([FromBody] AddWalkRequestDto addWalkRequestDto)
    {
        // imapper  DTO -> Domain
        var walkDomain = mapper.Map<Walk>(addWalkRequestDto);

        // add the walk to the database using the repository interface and save changes
        walkDomain = await walkRepository.CreateAsync(walkDomain);

        // Domain -> DTO
        return Ok(mapper.Map<WalkDto>(walkDomain));
    }


    //Get All
    // GET: /api/walks
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var walksDomain = await walkRepository.GetAllAsync();

        // using AutoMapper to map Domain -> DTO
        // var walksDto = mapper.Map<List<WalkDto>>(walksDomain);

        return Ok(mapper.Map<List<WalkDto>>(walksDomain)); //returning the WalkDto
    }


        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var walkDomain = await walkRepository.GetByIdAsync(id);

            if (walkDomain == null)
            {
                return NotFound();// Return 404 Not Found if the walk with the specified ID does not exist
            }

            // Domain -> DTO
            //var walkDto = mapper.Map<WalkDto>(walkDomain);

            return Ok(mapper.Map<WalkDto>(walkDomain));
        }



}

