namespace GameVault.Api.DTOs;

public class VideoGameDetailsDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Genre { get; set; }
    public int ReleaseYear { get; set; }
    public decimal Price { get; set; }

    public GameStudioDto GameStudio { get; set; }

    public ICollection<GameReviewDto> Reviews { get; set; }
}

public class GameStudioDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Country { get; set; }
    public int FoundedYear { get; set; }
}
