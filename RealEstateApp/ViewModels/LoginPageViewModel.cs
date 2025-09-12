using RealEstateApp.Services;
using System.Windows.Input;

namespace RealEstateApp.ViewModels;

public class LoginPageViewModel : BaseViewModel
{
    private readonly IAuthenticationService _authenticationService;
    
    private string _username = string.Empty;
    private string _password = string.Empty;
    private bool _isLoginEnabled = true;
    private string _errorMessage = string.Empty;
    private bool _isErrorVisible = false;

    public LoginPageViewModel(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
        Title = "Log Ind";
    }

    public string Username
    {
        get => _username;
        set
        {
            SetProperty(ref _username, value);
            UpdateLoginEnabled();
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            SetProperty(ref _password, value);
            UpdateLoginEnabled();
        }
    }

    public bool IsLoginEnabled
    {
        get => _isLoginEnabled;
        set => SetProperty(ref _isLoginEnabled, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public bool IsErrorVisible
    {
        get => _isErrorVisible;
        set => SetProperty(ref _isErrorVisible, value);
    }

    private Command loginCommand;
    public ICommand LoginCommand => loginCommand ??= new Command(async () => await LoginAsync(), () => CanLogin());

    private Command demoLoginCommand;
    public ICommand DemoLoginCommand => demoLoginCommand ??= new Command(() => FillDemoCredentials());

    private void UpdateLoginEnabled()
    {
        IsLoginEnabled = !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password) && !IsBusy;
        loginCommand?.ChangeCanExecute();
    }

    private bool CanLogin()
    {
        return !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password) && !IsBusy;
    }

    private async Task LoginAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            IsErrorVisible = false;
            ErrorMessage = string.Empty;

            var result = await _authenticationService.LoginAsync(Username, Password);

            if (result.Succeeded)
            {
                // Login successful - navigate to main app
                await Shell.Current.GoToAsync("///propertylist");
            }
            else
            {
                // Show error
                ErrorMessage = result.ErrorMessage;
                IsErrorVisible = true;
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Der opstod en fejl: {ex.Message}";
            IsErrorVisible = true;
        }
        finally
        {
            IsBusy = false;
            UpdateLoginEnabled();
        }
    }

    private void FillDemoCredentials()
    {
        Username = "demo";
        Password = "demo";
    }

    public async Task CheckAutoLoginAsync()
    {
        try
        {
            var isAuthenticated = await _authenticationService.IsAuthenticatedAsync();
            if (isAuthenticated)
            {
                // User already logged in - navigate to main app
                await Shell.Current.GoToAsync("///propertylist");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Auto-login check failed: {ex.Message}");
        }
    }
}