using GameVault.Api.Controllers;
using GameVault.Api.Data;
using GameVault.Api.DTOs;
using GameVault.Api.Models;
using GameVault.Api.Repos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace GameVault.Tests;

public class UnitTest1
{
    private static DbContextOptions<AppDbContext> NewOptions()
    {
        return new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
    }

    private static GameStudio Studio(int id = 1)
    {
        return new GameStudio
        {
            Id = id,
            Name = "Test Studio",
            Country = "Canada",
            FoundedYear = 2005
        };
    }

    private static VideoGame Game(int id = 1, string genre = "RPG")
    {
        return new VideoGame
        {
            Id = id,
            Title = $"Test Game {id}",
            Genre = genre,
            ReleaseYear = 2024,
            Price = 59.99m,
            GameStudioId = 1
        };
    }

    private static GameReview Review()
    {
        return new GameReview
        {
            Id = 1,
            ReviewerName = "Test Reviewer",
            Rating = 9,
            Comment = "Excellent game",
            VideoGameId = 1
        };
    }

    private static GameStudio SampleStudio()
    {
        return new GameStudio
        {
            Id = 1,
            Name = "Test Studio",
            Country = "Canada",
            FoundedYear = 2005,
            Games = new List<VideoGame>()
        };
    }

    private static VideoGame SampleGame(int id = 1)
    {
        return new VideoGame
        {
            Id = id,
            Title = "Test Game",
            Genre = "RPG",
            ReleaseYear = 2024,
            Price = 59.99m,
            GameStudioId = 1,
            GameStudio = SampleStudio(),
            Reviews = new List<GameReview>()
        };
    }

    private static GameReview SampleReview(int id = 1)
    {
        return new GameReview
        {
            Id = id,
            ReviewerName = "Test Reviewer",
            Rating = 9,
            Comment = "Excellent game",
            VideoGameId = 1
        };
    }

    // ==========================================
    // GAME REPOSITORY UNIT TESTS
    // ==========================================

    // Test 1: Add a video game
    [Fact]
    public async Task CreateVideoGame_SavesGameToDatabase()
    {
        // Arrange
        var options = NewOptions();

        await using (var seed = new AppDbContext(options))
        {
            seed.GameStudios.Add(Studio());
            await seed.SaveChangesAsync();
        }

        await using var context = new AppDbContext(options);

        var repository = new GameRepository(context);
        var game = Game(id: 0);

        game.Title = "New Game";

        // Act
        var created = repository.CreateVideoGame(game);

        // Assert
        await using var verify = new AppDbContext(options);

        Assert.True(created.Id > 0);

        var saved = await verify.VideoGames.FindAsync(created.Id);

        Assert.NotNull(saved);
        Assert.Equal("New Game", saved.Title);
        Assert.Equal("RPG", saved.Genre);
        Assert.Equal(1, saved.GameStudioId);
        Assert.Equal(59.99m, saved.Price);
    }

    // Test 2: Retrieve a game with its details
    [Fact]
    public async Task GetVideoGameById_ReturnsStudioAndReviews()
    {
        // Arrange
        var options = NewOptions();

        await using (var seed = new AppDbContext(options))
        {
            seed.GameStudios.Add(Studio());
            seed.VideoGames.Add(Game());
            seed.GameReviews.Add(Review());

            await seed.SaveChangesAsync();
        }

        await using var context = new AppDbContext(options);

        var repository = new GameRepository(context);

        // Act
        var result = repository.GetVideoGameById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Test Game 1", result.Title);

        Assert.NotNull(result.GameStudio);
        Assert.Equal("Test Studio", result.GameStudio.Name);

        var review = Assert.Single(result.Reviews);

        Assert.Equal("Test Reviewer", review.ReviewerName);
        Assert.Equal(9, review.Rating);
    }

    // Test 3: Filter games by genre
    [Fact]
    public async Task GetVideoGamesByGenre_ReturnsOnlyMatchingGames()
    {
        // Arrange
        var options = NewOptions();

        await using (var seed = new AppDbContext(options))
        {
            seed.GameStudios.Add(Studio());

            seed.VideoGames.AddRange(
                Game(1),
                Game(2, "Action"),
                Game(3)
            );

            await seed.SaveChangesAsync();
        }

        await using var context = new AppDbContext(options);

        var repository = new GameRepository(context);

        // Act
        var result = repository.GetVideoGamesByGenre("RPG");

        // Assert
        Assert.Equal(2, result.Count());

        Assert.All(result, game =>
            Assert.Equal("RPG", game.Genre));

        Assert.Equal(
            new[] { 1, 3 },
            result.Select(g => g.Id)
                  .OrderBy(id => id)
                  .ToArray()
        );

        Assert.All(result, game =>
            Assert.NotNull(game.GameStudio));
    }

    // Test 4: Delete a video game
    [Fact]
    public async Task DeleteVideoGame_RemovesExistingGame()
    {
        // Arrange
        var options = NewOptions();

        await using (var seed = new AppDbContext(options))
        {
            seed.GameStudios.Add(Studio());
            seed.VideoGames.AddRange(Game(1), Game(2));

            await seed.SaveChangesAsync();
        }

        await using var context = new AppDbContext(options);

        var repository = new GameRepository(context);

        // Act
        var deleted = repository.DeleteVideoGame(1);

        // Assert
        Assert.True(deleted);

        await using var verify = new AppDbContext(options);

        Assert.Null(await verify.VideoGames.FindAsync(1));
        Assert.NotNull(await verify.VideoGames.FindAsync(2));
    }

    // ==========================================
    // STUDIO REPOSITORY UNIT TESTS
    // ==========================================

    // Test 5: Add a game studio
    [Fact]
    public async Task CreateGameStudio_SavesStudioToDatabase()
    {
        // Arrange
        var options = NewOptions();

        await using var context = new AppDbContext(options);

        var repository = new StudioRepository(context);
        var studio = Studio(id: 0);

        // Act
        var created = repository.CreateGameStudio(studio);

        // Assert
        Assert.True(created.Id > 0);

        await using var verify = new AppDbContext(options);

        var saved = await verify.GameStudios.FindAsync(created.Id);

        Assert.NotNull(saved);
        Assert.Equal("Test Studio", saved.Name);
        Assert.Equal("Canada", saved.Country);
        Assert.Equal(2005, saved.FoundedYear);
    }

    // Test 6: Retrieve a studio with its games
    [Fact]
    public async Task GetStudioById_ReturnsStudioWithGames()
    {
        // Arrange
        var options = NewOptions();

        await using (var seed = new AppDbContext(options))
        {
            seed.GameStudios.Add(Studio());
            seed.VideoGames.Add(Game());

            await seed.SaveChangesAsync();
        }

        await using var context = new AppDbContext(options);

        var repository = new StudioRepository(context);

        // Act
        var result = repository.GetStudioById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Studio", result.Name);

        var game = Assert.Single(result.Games);

        Assert.Equal("Test Game 1", game.Title);
    }

    // Test 7: Delete a game studio
    [Fact]
    public async Task DeleteGameStudio_RemovesStudioFromDatabase()
    {
        // Arrange
        var options = NewOptions();

        await using (var seed = new AppDbContext(options))
        {
            seed.GameStudios.AddRange(Studio(1), Studio(2));

            await seed.SaveChangesAsync();
        }

        await using var context = new AppDbContext(options);

        var repository = new StudioRepository(context);

        // Act
        var deleted = repository.DeleteGameStudio(1);

        // Assert
        Assert.True(deleted);

        await using var verify = new AppDbContext(options);

        Assert.Null(await verify.GameStudios.FindAsync(1));
        Assert.NotNull(await verify.GameStudios.FindAsync(2));
    }

    // ==========================================
    // GAMES CONTROLLER UNIT TESTS
    // ==========================================

    // Test 8: Retrieve an existing game - 200 OK
    [Fact]
    public void GetVideoGameById_ExistingGame_Returns200Ok()
    {
        // Arrange
        var games = new Mock<IGameRepository>(MockBehavior.Strict);
        var studios = new Mock<IStudioRepository>(MockBehavior.Strict);

        var game = SampleGame();

        game.Reviews.Add(new GameReview
        {
            Id = 5,
            ReviewerName = "Reviewer",
            Rating = 9,
            Comment = "Excellent game",
            VideoGameId = 1
        });

        games.Setup(r => r.GetVideoGameById(1))
            .Returns(game);

        var controller = new GamesController(
            games.Object, studios.Object);

        // Act
        var result = controller.GetVideoGameById(1);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result.Result);

        Assert.Equal(200, ok.StatusCode);

        var dto = Assert.IsType<VideoGameDetailsDto>(ok.Value);

        Assert.Equal(1, dto.Id);
        Assert.Equal("Test Game", dto.Title);
        Assert.Equal("Test Studio", dto.GameStudio.Name);
        Assert.Equal(9, Assert.Single(dto.Reviews).Rating);

        games.Verify(
            r => r.GetVideoGameById(1),
            Times.Once());
    }

    // Test 9: Retrieve a missing game - 404 Not Found
    [Fact]
    public void GetVideoGameById_MissingGame_Returns404NotFound()
    {
        // Arrange
        var games = new Mock<IGameRepository>(MockBehavior.Strict);
        var studios = new Mock<IStudioRepository>(MockBehavior.Strict);

        games.Setup(r => r.GetVideoGameById(999))
            .Returns((VideoGame?)null);

        var controller = new GamesController(
            games.Object, studios.Object);

        // Act
        var result = controller.GetVideoGameById(999);

        // Assert
        var notFound = Assert.IsType<NotFoundResult>(result.Result);

        Assert.Equal(404, notFound.StatusCode);

        games.Verify(
            r => r.GetVideoGameById(999),
            Times.Once());
    }

    // Test 10: Create a valid game - 201 Created
    [Fact]
    public void CreateVideoGame_ValidGame_Returns201CreatedAtAction()
    {
        // Arrange
        var games = new Mock<IGameRepository>(MockBehavior.Strict);
        var studios = new Mock<IStudioRepository>(MockBehavior.Strict);

        var input = SampleGame(0);
        var saved = SampleGame(12);

        studios.Setup(r => r.GetStudioById(1))
            .Returns(SampleStudio());

        games.Setup(r => r.CreateVideoGame(input))
            .Returns(saved);

        var controller = new GamesController(
            games.Object, studios.Object);

        // Act
        var result = controller.CreateVideoGame(input);

        // Assert
        var created =
            Assert.IsType<CreatedAtActionResult>(result.Result);

        Assert.Equal(201, created.StatusCode);

        Assert.Equal(
            nameof(GamesController.GetVideoGameById),
            created.ActionName);

        Assert.NotNull(created.RouteValues);

        Assert.Equal(
            12,
            Assert.IsType<int>(created.RouteValues["id"]));

        Assert.Same(
            saved,
            Assert.IsType<VideoGame>(created.Value));

        studios.Verify(
            r => r.GetStudioById(1),
            Times.Once());

        games.Verify(
            r => r.CreateVideoGame(input),
            Times.Once());
    }

    // Test 11: Create game with invalid studio - 400 Bad Request
    [Fact]
    public void CreateVideoGame_MissingStudio_Returns400BadRequest()
    {
        // Arrange
        var games = new Mock<IGameRepository>(MockBehavior.Strict);
        var studios = new Mock<IStudioRepository>(MockBehavior.Strict);

        var input = SampleGame(0);
        input.GameStudioId = 999;

        studios.Setup(r => r.GetStudioById(999))
            .Returns((GameStudio?)null);

        var controller = new GamesController(
            games.Object, studios.Object);

        // Act
        var result = controller.CreateVideoGame(input);

        // Assert
        var badRequest =
            Assert.IsType<BadRequestObjectResult>(result.Result);

        Assert.Equal(400, badRequest.StatusCode);

        Assert.Equal(
            "The selected game studio does not exist.",
            badRequest.Value);

        studios.Verify(
            r => r.GetStudioById(999),
            Times.Once());

        games.Verify(
            r => r.CreateVideoGame(It.IsAny<VideoGame>()),
            Times.Never());
    }

    // Test 12: Delete existing game - 204 No Content
    [Fact]
    public void DeleteVideoGame_ExistingGame_Returns204NoContent()
    {
        // Arrange
        var games = new Mock<IGameRepository>(MockBehavior.Strict);
        var studios = new Mock<IStudioRepository>(MockBehavior.Strict);

        games.Setup(r => r.DeleteVideoGame(1))
            .Returns(true);

        var controller = new GamesController(
            games.Object, studios.Object);

        // Act
        var result = controller.DeleteVideoGame(1);
        
        // Assert
        var noContent = Assert.IsType<NoContentResult>(result);

        Assert.Equal(204, noContent.StatusCode);

        games.Verify(
            r => r.DeleteVideoGame(1),
            Times.Once());
    }

    // ==========================================
    // REVIEWS CONTROLLER UNIT TESTS
    // ==========================================

    // Test 13: Create valid review - 201 Created
    [Fact]
    public void CreateGameReview_ValidReview_Returns201CreatedAtAction()
    {
        // Arrange
        var reviews =
            new Mock<IReviewRepository>(MockBehavior.Strict);
        var games = new Mock<IGameRepository>(MockBehavior.Strict);


        var input = SampleReview(0);
        var saved = SampleReview(7);

        games.Setup(g => g.GetVideoGameById(input.VideoGameId))
            .Returns(SampleGame(input.VideoGameId));

        reviews.Setup(r => r.CreateGameReview(input))
            .Returns(saved);

        var controller = new ReviewsController(reviews.Object, games.Object);

        // Act
        var result = controller.CreateGameReview(input);

        // Assert
        var created =
            Assert.IsType<CreatedAtActionResult>(result.Result);

        Assert.Equal(201, created.StatusCode);

        Assert.Equal(
            nameof(ReviewsController.GetGameReviewById),
            created.ActionName);

        Assert.NotNull(created.RouteValues);

        Assert.Equal(
            7,
            Assert.IsType<int>(created.RouteValues["id"]));

        Assert.Same(
            saved,
            Assert.IsType<GameReview>(created.Value));

        reviews.Verify(
            r => r.CreateGameReview(input),
            Times.Once());
    }

    // Test 14: Submit invalid review - 400 Bad Request
    [Fact]
    public void CreateGameReview_InvalidModelState_Returns400BadRequest()
    {
        // Arrange
        var reviews =
            new Mock<IReviewRepository>(MockBehavior.Strict);
        var games = new Mock<IGameRepository>(MockBehavior.Strict);

        var controller = new ReviewsController(reviews.Object, games.Object);

        var input = SampleReview(0);
        input.Rating = 15;

        controller.ModelState.AddModelError(
            nameof(GameReview.Rating),
            "Rating must be between 1 and 10.");

        // Act
        var result = controller.CreateGameReview(input);

        // Assert
        var badRequest =
            Assert.IsType<BadRequestObjectResult>(result.Result);

        Assert.Equal(400, badRequest.StatusCode);

        var errors =
            Assert.IsType<SerializableError>(badRequest.Value);

        Assert.True(
            errors.ContainsKey(nameof(GameReview.Rating)));

        reviews.Verify(
            r => r.CreateGameReview(It.IsAny<GameReview>()),
            Times.Never());
    }

    // Test 15: Delete existing review - 204 No Content
    [Fact]
    public void DeleteGameReviewById_ExistingReview_Returns204NoContent()
    {
        // Arrange
        var reviews =
            new Mock<IReviewRepository>(MockBehavior.Strict);
        var games = new Mock<IGameRepository>(MockBehavior.Strict);

        reviews.Setup(r => r.DeleteGameReviewById(1))
            .Returns(true);

        var controller = new ReviewsController(reviews.Object, games.Object);

        // Act
        var result = controller.DeleteGameReviewById(1);

        // Assert
        var noContent = Assert.IsType<NoContentResult>(result);

        Assert.Equal(204, noContent.StatusCode);

        reviews.Verify(
            r => r.DeleteGameReviewById(1),
            Times.Once());
    }

    // Test 16: Delete missing review - 404 Not Found
    [Fact]
    public void DeleteGameReviewById_MissingReview_Returns404NotFound()
    {
        // Arrange
        var reviews =
            new Mock<IReviewRepository>(MockBehavior.Strict);
        var games = new Mock<IGameRepository>(MockBehavior.Strict);

        reviews.Setup(r => r.DeleteGameReviewById(999))
            .Returns(false);

        var controller = new ReviewsController(reviews.Object, games.Object);

        // Act
        var result = controller.DeleteGameReviewById(999);

        // Assert
        var notFound = Assert.IsType<NotFoundResult>(result);

        Assert.Equal(404, notFound.StatusCode);

        reviews.Verify(
            r => r.DeleteGameReviewById(999),
            Times.Once());
    }
}