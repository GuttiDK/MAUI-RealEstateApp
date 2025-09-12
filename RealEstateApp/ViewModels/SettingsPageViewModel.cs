using System.Collections.ObjectModel;
using System.Windows.Input;
using RealEstateApp.Services;

namespace RealEstateApp.ViewModels;

public class SettingsPageViewModel : BaseViewModel
{
    private const string VolumeKey = "TextToSpeech_Volume";
    private const string PitchKey = "TextToSpeech_Pitch";
    private const string LocaleKey = "TextToSpeech_Locale";
    
    private const double DefaultVolume = 0.5;
    private const double DefaultPitch = 1.0;

    private readonly ITextToSpeech textToSpeech;
    private readonly IAuthenticationService authenticationService;
    
    private double _volume;
    private double _pitch;
    private Locale _selectedLocale;
    private ObservableCollection<Locale> _locales;

    public SettingsPageViewModel(ITextToSpeech textToSpeech, IAuthenticationService authenticationService)
    {
        this.textToSpeech = textToSpeech;
        this.authenticationService = authenticationService;
        Title = "Settings";
        Locales = new ObservableCollection<Locale>();
        
        // Load saved settings
        LoadSettings();
        
        // Load locales
        LoadLocalesAsync();
    }

    public double Volume
    {
        get => _volume;
        set => SetProperty(ref _volume, value);
    }

    public double Pitch
    {
        get => _pitch;
        set
        {
            // Ensure pitch is never 0.0 or negative
            var adjustedValue = value <= 0.0 ? 0.1 : value;
            SetProperty(ref _pitch, adjustedValue);
        }
    }

    public Locale SelectedLocale
    {
        get => _selectedLocale;
        set => SetProperty(ref _selectedLocale, value);
    }

    public ObservableCollection<Locale> Locales
    {
        get => _locales;
        set => SetProperty(ref _locales, value);
    }

    private Command resetToDefaultCommand;
    public ICommand ResetToDefaultCommand => resetToDefaultCommand ??= new Command(ResetToDefault);

    private Command logoutCommand;
    public ICommand LogoutCommand => logoutCommand ??= new Command(async () => await LogoutAsync());

    private void LoadSettings()
    {
        Volume = Preferences.Get(VolumeKey, DefaultVolume);
        Pitch = Preferences.Get(PitchKey, DefaultPitch);
        
        // Load saved locale
        var savedLocale = Preferences.Get(LocaleKey, string.Empty);
        if (!string.IsNullOrEmpty(savedLocale))
        {
            // We'll set this after locales are loaded
        }
    }

    public void SaveSettings()
    {
        Preferences.Set(VolumeKey, Volume);
        Preferences.Set(PitchKey, Pitch);
        
        if (SelectedLocale != null)
        {
            Preferences.Set(LocaleKey, SelectedLocale.Id);
        }
    }

    private void ResetToDefault()
    {
        Volume = DefaultVolume;
        Pitch = DefaultPitch;
        
        // Reset to first locale if available
        if (Locales?.Any() == true)
        {
            SelectedLocale = Locales.FirstOrDefault();
        }
    }

    private async Task LogoutAsync()
    {
        try
        {
            var confirmLogout = await Shell.Current.DisplayAlert(
                "Log Ud", 
                "Er du sikker på, at du vil logge ud?", 
                "Ja", 
                "Nej");

            if (confirmLogout)
            {
                await authenticationService.LogoutAsync();
                
                // Navigate to login page
                await Shell.Current.GoToAsync("//login");
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Fejl", $"Der opstod en fejl ved udlogning: {ex.Message}", "OK");
        }
    }

    private async void LoadLocalesAsync()
    {
        try
        {
            var locales = await textToSpeech.GetLocalesAsync();
            Locales.Clear();
            
            foreach (var locale in locales)
            {
                Locales.Add(locale);
            }

            // Set saved locale or default to first one
            var savedLocale = Preferences.Get(LocaleKey, string.Empty);
            if (!string.IsNullOrEmpty(savedLocale))
            {
                SelectedLocale = Locales.FirstOrDefault(l => l.Id == savedLocale) ?? Locales.FirstOrDefault();
            }
            else
            {
                SelectedLocale = Locales.FirstOrDefault();
            }
        }
        catch (Exception ex)
        {
            // Handle error loading locales
            System.Diagnostics.Debug.WriteLine($"Error loading locales: {ex.Message}");
        }
    }
}