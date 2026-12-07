namespace GameVault.Api.DTOs;

public class StudioDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Country { get; set; }
    public int FoundedYear { get; set; }

    public ICollection<VideoGameDto> Games { get; set; }
}

public class VideoGameDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Genre { get; set; }
    public int ReleaseYear { get; set; }
    public decimal Price { get; set; }

    public GameStudioDto GameStudio { get; set; }
}