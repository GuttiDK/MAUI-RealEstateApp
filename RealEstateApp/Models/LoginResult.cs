namespace RealEstateApp.Models;

public class LoginResult
{
    public bool Succeeded { get; set; }
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
}