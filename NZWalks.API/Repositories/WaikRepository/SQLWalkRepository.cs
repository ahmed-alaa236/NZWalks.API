
using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Repositories.WaikRepository;


//Primary Constructor
public class SQLWalkRepository(NZWalksDbContext dbContext)
: IWalkRepository
{
    private readonly NZWalksDbContext _dbContext = dbContext;








    public async Task<Walk> CreateAsync(Walk walk)
    {
        await _dbContext.Walks.AddAsync(walk);
        await _dbContext.SaveChangesAsync();

        return walk;

    }

    public async Task<List<Walk>> GetAllAsync()
    {
         return await _dbContext.Walks.ToListAsync();
    }

}
