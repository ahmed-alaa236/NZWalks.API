
using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Repositories;

public class SQLRegionRepository : IRegionRepository
{
    private readonly NZWalksDbContext dbContext;

    public SQLRegionRepository(NZWalksDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    // GET ALL
    public async Task<List<Region>> GetAllAsync()
    {
        return await dbContext.Regions
            .AsNoTracking()
            .OrderBy(r => r.Name)
            .ToListAsync();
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
        var region = await dbContext.Regions
            .FirstOrDefaultAsync(r => r.Id == id);

        if (region is null)
        {
            return null;
        }

        dbContext.Regions.Remove(region);
        await dbContext.SaveChangesAsync();

        return region;
    }
}
