using RealEstateApp.Models;

namespace RealEstateApp.Services;

public interface IAuthenticationService
{
    Task<LoginResult> LoginAsync(string username, string password);
    Task LogoutAsync();
    Task<bool> IsAuthenticatedAsync();
    Task<string> GetAccessTokenAsync();
}

public class AuthenticationService : IAuthenticationService
{
    private const string AccessTokenKey = "access_token";
    private const string RefreshTokenKey = "refresh_token";
    
    // Demo credentials - i praksis ville disse komme fra en API
    private readonly Dictionary<string, string> _validCredentials = new()
    {
        { "admin", "password123" },
        { "user", "user123" },
        { "demo", "demo" }
    };

    public async Task<LoginResult> LoginAsync(string username, string password)
    {
        await Task.Delay(1000); // Simuler network delay

        // Valider credentials
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return new LoginResult 
            { 
                Succeeded = false, 
                ErrorMessage = "Brugernavn og adgangskode er påkrævet" 
            };
        }

        if (!_validCredentials.ContainsKey(username) || _validCredentials[username] != password)
        {
            return new LoginResult 
            { 
                Succeeded = false, 
                ErrorMessage = "Ugyldigt brugernavn eller adgangskode" 
            };
        }

        // Generer tokens (normalt ville disse komme fra en server)
        var random = new Random();
        var accessToken = $"access_{random.Next(100000, 999999)}_{DateTime.UtcNow.Ticks}";
        var refreshToken = $"refresh_{random.Next(100000, 999999)}_{DateTime.UtcNow.Ticks}";

        // Gem tokens sikkert
        await SecureStorage.Default.SetAsync(AccessTokenKey, accessToken);
        await SecureStorage.Default.SetAsync(RefreshTokenKey, refreshToken);

        return new LoginResult
        {
            Succeeded = true,
            AccessToken = accessToken,
            RefreshToken = refreshToken
        };
    }

    public async Task LogoutAsync()
    {
        // Fjern tokens fra sikker storage
        SecureStorage.Default.Remove(AccessTokenKey);
        SecureStorage.Default.Remove(RefreshTokenKey);
        
        await Task.CompletedTask;
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        try
        {
            var accessToken = await SecureStorage.Default.GetAsync(AccessTokenKey);
            return !string.IsNullOrEmpty(accessToken);
        }
        catch
        {
            return false;
        }
    }

    public async Task<string> GetAccessTokenAsync()
    {
        try
        {
            return await SecureStorage.Default.GetAsync(AccessTokenKey) ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }
}