using NZWalks.API.Models.Domain;
namespace NZWalks.API.Repositories.WaikRepository;

public interface IWalkRepository
{
        Task<Walk> CreateAsync(Walk walk);

}
