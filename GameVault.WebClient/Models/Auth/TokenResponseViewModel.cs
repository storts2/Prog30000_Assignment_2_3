namespace GameVault.WebClient.Models.Auth;

public class TokenResponseViewModel
{
    public string Token { get; set; }
    public string Email { get; set; }
    public DateTime Expiration { get; set; }
    public List<string> Roles { get; set; }
}
