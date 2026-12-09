using GameVault.WebClient.Models.Auth;
using GameVault.WebClient.Models.Games;
using GameVault.WebClient.Models.Reviews;
using GameVault.WebClient.Models.Studios;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace GameVault.WebClient.Services;

public class GameVaultApiService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public GameVaultApiService(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
    {
        _httpClientFactory = httpClientFactory;
        _httpContextAccessor = httpContextAccessor;
    }

    private HttpClient CreateAuthorizedClient(bool authorized = true)
    {
        var client = _httpClientFactory.CreateClient("GameVaultApi");

        var token = _httpContextAccessor.HttpContext?.Session.GetString("JWToken");

        if (authorized && !string.IsNullOrWhiteSpace(token))
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return client;
    }

    // Auth
    public async Task<TokenResponseViewModel> LoginAsync(LoginViewModel model)
    {
        var client = _httpClientFactory.CreateClient("GameVaultApi");
        var content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");
        var response = await client.PostAsync("api/auth/login", content);

        if (!response.IsSuccessStatusCode) return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<TokenResponseViewModel>(json, _jsonOptions);
    }

    public async Task<bool> RegisterAsync(RegisterViewModel model)
    {
        var client = _httpClientFactory.CreateClient("GameVaultApi");
        var content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");
        var response = await client.PostAsync("api/auth/register", content);

        return response.IsSuccessStatusCode;
    }

    // Games
    public async Task<(bool isUnauthorized, List<VideoGameViewModel>)> GetAllGames()
    {
        HttpClient client = CreateAuthorizedClient();
        var response = await client.GetAsync("api/games");

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return (true, new List<VideoGameViewModel>());
        }

        string json = await response.Content.ReadAsStringAsync();
        List<VideoGameViewModel> items = JsonSerializer.Deserialize<List<VideoGameViewModel>>(json, _jsonOptions) ?? new List<VideoGameViewModel>();

        return (false, items);
    }

    public async Task<(bool isUnauthorized, List<VideoGameViewModel>)> GetAllGamesByGenre(string genre)
    {
        HttpClient client = CreateAuthorizedClient();
        var response = await client.GetAsync($"api/games/genre/{genre}");

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return (true, new List<VideoGameViewModel>());
        }

        string json = await response.Content.ReadAsStringAsync();
        List<VideoGameViewModel> items = JsonSerializer.Deserialize<List<VideoGameViewModel>>(json, _jsonOptions) ?? new List<VideoGameViewModel>();

        return (false, items);
    }

    public async Task<VideoGameDetailsViewModel> GetVideoGameDetails(int id)
    {
        HttpClient client = CreateAuthorizedClient();
        var response = await client.GetAsync($"api/games/{id}");

        string json = await response.Content.ReadAsStringAsync();
        VideoGameDetailsViewModel videoGame = JsonSerializer.Deserialize<VideoGameDetailsViewModel>(json, _jsonOptions) ?? new VideoGameDetailsViewModel();

        return videoGame;
    }

    public async Task<bool> UpdateGame(int id, VideoGameFormViewModel model)
    {
        HttpClient client = CreateAuthorizedClient();

        StringContent content = new StringContent(
            JsonSerializer.Serialize(model),
            Encoding.UTF8,
            "application/json"
        );

        var response = await client.PutAsync($"api/games/{id}", content);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> CreateVideoGame(VideoGameFormViewModel model)
    {
        HttpClient client = CreateAuthorizedClient();

        StringContent content = new StringContent(
            JsonSerializer.Serialize(model),
            Encoding.UTF8,
            "application/json"
        );

        var response = await client.PostAsync($"api/games", content);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteGameById(int id)
    {
        HttpClient client = CreateAuthorizedClient();
        var response = await client.DeleteAsync($"api/games/{id}");

        return response.IsSuccessStatusCode;
    }

    // Studios
    public async Task<List<StudioViewModel>> GetAllStudios()
    {
        HttpClient client = CreateAuthorizedClient();
        var response = await client.GetAsync($"api/studios");

        string json = await response.Content.ReadAsStringAsync();
        List<StudioViewModel> studios = JsonSerializer.Deserialize<List<StudioViewModel>>(json, _jsonOptions) ?? new List<StudioViewModel>();

        return studios;
    }

    public async Task<StudioDetailsViewModel> GetStudioById(int id)
    {
        HttpClient client = CreateAuthorizedClient();
        var response = await client.GetAsync($"api/studios/{id}");

        string json = await response.Content.ReadAsStringAsync();
        StudioDetailsViewModel studio = JsonSerializer.Deserialize<StudioDetailsViewModel>(json, _jsonOptions) ?? new StudioDetailsViewModel();

        return studio;
    }

    public async Task<bool> UpdateStudio(int id, StudioFormViewModel model)
    {
        HttpClient client = CreateAuthorizedClient();

        StringContent content = new StringContent(
            JsonSerializer.Serialize(model),
            Encoding.UTF8,
            "application/json"
        );

        var response = await client.PutAsync($"api/studios/{id}", content);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> CreateGameStudio(StudioFormViewModel model)
    {
        HttpClient client = CreateAuthorizedClient();

        StringContent content = new StringContent(
            JsonSerializer.Serialize(model),
            Encoding.UTF8,
            "application/json"
        );

        var response = await client.PostAsync($"api/studios", content);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteStudioById(int id)
    {
        HttpClient client = CreateAuthorizedClient();
        var response = await client.DeleteAsync($"api/studios/{id}");

        return response.IsSuccessStatusCode;
    }

    // Reviews
    public async Task<List<GameReviewViewModel>> GetGameReviewsById(int id)
    {
        HttpClient client = CreateAuthorizedClient();

        var response = await client.GetAsync($"api/reviews/game/{id}");

        string json = await response.Content.ReadAsStringAsync();
        List<GameReviewViewModel> reviews = JsonSerializer.Deserialize<List<GameReviewViewModel>>(json, _jsonOptions) ?? new List<GameReviewViewModel>();

        return reviews;
    }

    public async Task<bool> CreateGameReview(CreateReviewViewModel model)
    {
        HttpClient client = CreateAuthorizedClient();

        StringContent content = new StringContent(
            JsonSerializer.Serialize(model),
            Encoding.UTF8,
            "application/json"
        );

        var response = await client.PostAsync($"api/reviews", content);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteReviewById(int id)
    {
        HttpClient client = CreateAuthorizedClient();
        var response = await client.DeleteAsync($"api/reviews/{id}");

        return response.IsSuccessStatusCode;
    }
}
