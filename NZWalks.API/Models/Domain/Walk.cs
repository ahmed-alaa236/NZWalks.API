namespace NZWalks.API.Models.Domain;

public class Walk
{
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double LengthInKm { get; set; }
        public string? WalkImageUrl { get; set; }

        // Foreign Keys / one to many relationship
        public Guid DifficultyId { get; set; }
        public Guid RegionId { get; set; }

        // Navigation Properties
        public Difficulty Difficulty { get; set; } = null!;
        public Region Region { get; set; } = null!;
}
