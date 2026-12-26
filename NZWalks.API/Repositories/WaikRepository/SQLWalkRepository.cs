
using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Repositories.WaikRepository;


//Primary Constructor
public class SQLWalkRepository(NZWalksDbContext dbContext)
: IWalkRepository
{
    private readonly NZWalksDbContext _dbContext = dbContext;







//create
    public async Task<Walk> CreateAsync(Walk walk)
    {
        await _dbContext.Walks.AddAsync(walk);
        await _dbContext.SaveChangesAsync();

        return walk;

    }
//get all
    public async Task<List<Walk>> GetAllAsync()
    {
         return await _dbContext.Walks
         .Include(w => w.Region) // Include the related Region entity
        .Include(w => w.Difficulty) // Include the related Difficulty entity
         .ToListAsync();
    }
//get by id
    public async Task<Walk?> GetByIdAsync(Guid id)
    {
        return await _dbContext.Walks
         .Include(w => w.Region) // Include the related Region entity
        .Include(w => w.Difficulty) // Include the related Difficulty entity
        .FirstOrDefaultAsync(w => w.Id == id);
    }

    
    public async Task<Walk?> UpdateAsync(Guid id, Walk walk)//id is from route and walk is from body
    {
        var existingWalk = await _dbContext.Walks.FirstOrDefaultAsync(w => w.Id == id);//var or null

        if (existingWalk == null)
        {
            return null; // Walk not found
        }

        // Update the properties of the existing walk
        existingWalk.Name = walk.Name;
        existingWalk.Description = walk.Description;
        existingWalk.LengthInKm = walk.LengthInKm;
        existingWalk.WalkImageUrl = walk.WalkImageUrl;
        existingWalk.DifficultyId = walk.DifficultyId;
        existingWalk.RegionId = walk.RegionId;

        await _dbContext.SaveChangesAsync();

        return await GetByIdAsync(id); // Return the updated walk with related entities 
    }
    public async Task<Walk?> DeleteAsync(Guid id)
    {
        var existingWalk = await _dbContext.Walks.FirstOrDefaultAsync(w => w.Id == id);

        if (existingWalk == null)
        {
            return null; // Walk not found
        }

        _dbContext.Walks.Remove(existingWalk);
        await _dbContext.SaveChangesAsync();

        return existingWalk; // Return the deleted walk
    }
}
