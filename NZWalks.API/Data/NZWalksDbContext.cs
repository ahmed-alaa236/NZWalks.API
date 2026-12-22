using Microsoft.EntityFrameworkCore;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Data;

public class NZWalksDbContext : DbContext
{
    public NZWalksDbContext(DbContextOptions<NZWalksDbContext> options)
        : base(options)
    {
    }

    public DbSet<Difficulty> Difficulties { get; set; }
    public DbSet<Region> Regions { get; set; }
    public DbSet<Walk> Walks { get; set; }

    // Seeding data in the database using OnModelCreating method.
    // The OnModelCreating method is overridden to configure the model and seed data in the database.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seeding data for Difficulties: Easy, Medium, Hard
        var difficulties = new List<Difficulty>
        {
            new Difficulty { Id = Guid.Parse("54466f17-02af-48e7-8ed3-5a4a8bfacf6f"), Name = "Easy" },
            new Difficulty { Id = Guid.Parse("ea294873-7a8c-4c0f-bfa7-a2eb492cbf8c"), Name = "Medium" },
            new Difficulty { Id = Guid.Parse("f808ddcd-b5e5-4d80-b732-1ca523e48434"), Name = "Hard" }
        };
//seeding data in the database for the Difficulties table using the HasData method of the modelBuilder.
        modelBuilder.Entity<Difficulty>().HasData(difficulties);

        // list of Regions data to be seeded in the database
        var regions = new List<Region>
        {
            new Region
            {
                Id = Guid.Parse("f7248fc3-2585-4efb-8d1d-1c555f4087f6"),
                Name = "Auckland",
                Code = "AKL",
                RegionImageUrl = "https://images.pexels.com/photos/5169056/pexels-photo-5169056.jpeg"
            },
            new Region
            {
                Id = Guid.Parse("6884f7d7-ad1f-4101-8df3-7a6fa7387d81"),
                Name = "Northland",
                Code = "NTL",
                RegionImageUrl = null
            },
            new Region
            {
                Id = Guid.Parse("14ceba71-4b51-4777-9b17-46602cf66153"),
                Name = "Bay Of Plenty",
                Code = "BOP",
                RegionImageUrl = null
            },
            new Region
            {
                Id = Guid.Parse("cfa06ed2-bf65-4b65-93ed-c9d286ddb0de"),
                Name = "Wellington",
                Code = "WGN",
                RegionImageUrl = "https://images.pexels.com/photos/4350631/pexels-photo-4350631.jpeg"
            }
        };
//seeding data in the database for the Regions table using the HasData method of the modelBuilder.
        modelBuilder.Entity<Region>().HasData(regions);
    }
}