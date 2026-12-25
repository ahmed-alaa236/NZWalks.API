namespace NZWalks.API.Models.Domain;

public class Difficulty
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    // Navigation Properties one to many relationship
    public ICollection<Walk> Walks { get; set; }

}
