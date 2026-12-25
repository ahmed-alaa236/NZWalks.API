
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

}
