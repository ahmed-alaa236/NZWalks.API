
using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using NZWalks.API.Repositories.RegionRepository;

namespace NZWalks.API.Repositories.RegionRepository;
 // SQLRegionRepository class implements the IRegionRepository interface and provides methods for performing CRUD operations on Region entities using Entity Framework Core.
public class SQLRegionRepository : IRegionRepository
{

    // Private field to hold the instance of NZWalksDbContext
    private readonly NZWalksDbContext dbContext;

    // Constructor to inject the NZWalksDbContext dependency
    public SQLRegionRepository(NZWalksDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    // GET ALL
    public async Task<List<Region>> GetAllAsync()
    {
        return await dbContext.Regions //START QUREY TYPE OF IQueryable<Region>
            .AsNoTracking() //AsNoTracking() is used to improve performance by disabling change tracking for the retrieved entities.
            .OrderBy(r => r.Id) //ORDER THE RESULT BY ID
            .ToListAsync(); //RUN THE QUERY AND RETURN THE RESULT AS A LIST OF REGION OBJECTS
    }

    // GET BY ID
    public async Task<Region?> GetByIdAsync(Guid id)
    {
        return await dbContext.Regions
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    // CREATE
    public async Task<Region> CreateAsync(Region region)
    {
        await dbContext.Regions.AddAsync(region);
        await dbContext.SaveChangesAsync();

        return region;
    }

    // UPDATE
    public async Task<Region?> UpdateAsync(Guid id, Region updatedRegion)
    {
        var existingRegion = await dbContext.Regions
            .FirstOrDefaultAsync(r => r.Id == id);

        if (existingRegion is null)
        {
            return null;
        }

        existingRegion.Code = updatedRegion.Code;
        existingRegion.Name = updatedRegion.Name;
        existingRegion.RegionImageUrl = updatedRegion.RegionImageUrl;

        await dbContext.SaveChangesAsync();

        return existingRegion;
    }

    // DELETE
    public async Task<Region?> DeleteAsync(Guid id)
    {
        var existingRegion = await dbContext.Regions
            .FirstOrDefaultAsync(r => r.Id == id);

        if (existingRegion is null)
        {
            return null;
        }

        dbContext.Regions.Remove(existingRegion);
        await dbContext.SaveChangesAsync();

        return existingRegion;
    }
}
