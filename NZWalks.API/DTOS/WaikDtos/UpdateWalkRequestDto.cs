namespace NZWalks.API.DTOS.WaikDtos;

public class UpdateWalkRequestDto
{
       //id come from route
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double LengthInKm { get; set; }
        public string? WalkImageUrl { get; set; }

        // Foreign Keys / one to many relationship
        public Guid DifficultyId { get; set; }
        public Guid RegionId { get; set; }
}
