using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Data;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.DTOS.Regions;
using NZWalks.API.Models.Domain;
using System.Linq.Expressions;
using AutoMapper;
using NZWalks.API.Repositories.RegionRepository;

namespace NZWalks.API.Controllers;



[ApiController]
[Route("api/[controller]")]



public class RegionsController(
    IRegionRepository regionRepository , IMapper mapper
) : ControllerBase //USING REPOSITORY PATTERN AND AUTOMAPPER





{

   // REPLACE EXPRESSION TREES WITH AUTOMAPPER
    /*
    private static readonly Expression<Func<Region, RegionDto>> // Expression tree to convert domain model to DTO
        ToDtoExpression = r => new RegionDto
        {
            Id = r.Id,
            Code = r.Code,
            Name = r.Name,
            RegionImageUrl = r.RegionImageUrl
        };

    private static readonly Func<Region, RegionDto> ToDto =
        ToDtoExpression.Compile();


*/


    // GET: api/regions
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var regions = await regionRepository.GetAllAsync();

        var regionDtos = mapper.Map<List<RegionDto>>(regions);

        return Ok(regionDtos);
    }

    // GET: api/regions/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var region = await regionRepository.GetByIdAsync(id);

        if (region is null)
            return NotFound();

        return Ok(mapper.Map<RegionDto>(region));
    }

    // POST: api/regions
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] AddRegionRequestDto request)
    {
        var region = new Region
        {
            Code = request.Code,
            Name = request.Name,
            RegionImageUrl = request.RegionImageUrl
        };

        await regionRepository.CreateAsync(region);

        var dto = mapper.Map<RegionDto>(region);

        return CreatedAtAction(
            nameof(GetById),
            new { id = dto.Id },
            dto
        );
    }

    // PUT: api/regions/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        [FromRoute] Guid id,
        [FromBody] UpdateRegionRequestDto request)
    {
        var updatedRegion = new Region
        {
            Code = request.Code,
            Name = request.Name,
            RegionImageUrl = request.RegionImageUrl
        };

        var region = await regionRepository.UpdateAsync(id, updatedRegion);

        if (region is null)
            return NotFound();

        return Ok(mapper.Map<RegionDto>(region));
    }


// DELETE: api/regions/{id}
    [HttpDelete("{id:guid}")]
public async Task<IActionResult> Delete([FromRoute] Guid id)
{
    var region = await regionRepository.DeleteAsync(id);

    if (region is null)
    {
        return NotFound();
    }

    var dto = mapper.Map<RegionDto>(region);

    return Ok(dto);
}
}



#region region Controllers before refactoring to use repository pattern 

/*


[ApiController]
[Route("api/[controller]")]

//C# 12+ / DI WITH DBCONTEXT
public class RegionsController(NZWalksDbContext dbContext) : ControllerBase
{

//EXPRESSION TREES TO CONVERT DOMAIN MODEL TO DTO - An Expression<TDelegate> represents code as an Expression Tree instead of an executable function.
private static readonly Expression<Func<Region, RegionDto>> ToDtoExpression =
            r => new RegionDto
            {
                Id = r.Id,
                Code = r.Code,
                Name = r.Name,
                RegionImageUrl = r.RegionImageUrl
            };
// Compile the expression tree into a delegate (function) that can be executed at runtime
private static readonly Func<Region, RegionDto> ToDto = ToDtoExpression.Compile();



// GET: api/regions
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<RegionDto> regions = await dbContext.Regions
                .AsNoTracking() // improves performance by not tracking changes to the entities
                .OrderBy(r => r.Name) //LAMBDA EXPRESSION - sort the regions by name in ascending order
                .Select(ToDtoExpression) // use the expression tree to project the domain model to DTO
                .ToListAsync();// execute the query and get the results as a list - List<RegionDto> regions 

            return Ok(regions);
        }







    // GET: api/regions/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        RegionDto? region = await dbContext.Regions
            .AsNoTracking()
            .Where(r => r.Id == id)
            .Select(ToDtoExpression)
            .FirstOrDefaultAsync();

        return region is null ? NotFound() : Ok(region);
    }


    // GET: api/Regions/{id} //getbyid WIITHOUT EXPRESSION TREES
    
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        // id is coming from the route, e.g., /api/regions/{id}
        // search for the region in the database using the provided id
        var regionDomain = await dbContext.Regions.FindAsync(id);

        if (regionDomain is null)
        {
            return NotFound();   // 404
        }

        // Domain → DTO
        var regionDto = new RegionDto
        {
            Id = regionDomain.Id,
            Code = regionDomain.Code,
            Name = regionDomain.Name,
            RegionImageUrl = regionDomain.RegionImageUrl
        };

        return Ok(regionDto);
    }






// POST: api/Regions //create

[HttpPost]
    public async Task<IActionResult> Create([FromBody] AddRegionRequestDto addRegionRequestDto)
    {
        //json body is automatically deserialized into the addRegionRequestDto parameter

        // ② DTO → Domain Model
        var regionDomain = new Region
        {
            Code = addRegionRequestDto.Code,
            Name = addRegionRequestDto.Name,
            RegionImageUrl = addRegionRequestDto.RegionImageUrl
        };

        //save the new region to the database 
        await dbContext.Regions.AddAsync(regionDomain);
        await dbContext.SaveChangesAsync();

        // ④ Domain → DTO FOR USING EXPRESSION TREES CONVERTING DOMAIN MODEL TO DTO .COMPILE 
       var dto = ToDto(regionDomain);

        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }





    // PUT: api/regions/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        [FromRoute] Guid id,
         [FromBody] UpdateRegionRequestDto request)
    {
        // get the region domain from the database by id
        var region = await dbContext.Regions.FirstOrDefaultAsync(r => r.Id == id);

        if (region is null) return NotFound();
        region.Code = request.Code;
        region.Name = request.Name;
        region.RegionImageUrl = request.RegionImageUrl;

        await dbContext.SaveChangesAsync();
        return Ok(ToDto(region));// Domain → DTO GET BY ID USING EXPRESSION TREES
    }
      //update region WITHOUT EXPRESSION TREES

[HttpPut("{id:guid}")]
public async Task<IActionResult> Update(
[FromRoute] Guid id,
[FromBody] UpdateRegionRequestDto updateRegionRequestDto)
{
    // get the region domain from the database by id
    var regionDomain = await dbContext.Regions.FirstOrDefaultAsync(r => r.Id == id);

    if (regionDomain is null)
    {
        return NotFound();
    }

    // ② DTO → Domain: assign the values from the DTO to the domain model
    regionDomain.Code = updateRegionRequestDto.Code;
    regionDomain.Name = updateRegionRequestDto.Name;
    regionDomain.RegionImageUrl = updateRegionRequestDto.RegionImageUrl;

    await dbContext.SaveChangesAsync();   // EF Core tracks the changes and updates the database
                                          // Domain → DTO
    var regionDto = new RegionDto
    {
        Id = regionDomain.Id,
        Code = regionDomain.Code,
        Name = regionDomain.Name,
        RegionImageUrl = regionDomain.RegionImageUrl
    };

    return Ok(regionDto);
}




// DELETE: api/regions/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var region = await dbContext.Regions.FirstOrDefaultAsync(r => r.Id == id);

            if (region is null) return NotFound();

            dbContext.Regions.Remove(region);
            await dbContext.SaveChangesAsync();

        return NoContent();




    //delete region WITHOUT EXPRESSION TREES
    [HttpDelete("{id:guid}")]
public async Task<IActionResult> Delete([FromRoute] Guid id)
{
    var regionDomain = await dbContext.Regions.FirstOrDefaultAsync(r => r.Id == id);

    if (regionDomain is null)
    {
        return NotFound();
    }

    dbContext.Regions.Remove(regionDomain);
    await dbContext.SaveChangesAsync();

    return NoContent();   
}



}
}*/
#endregion