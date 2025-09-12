using System.Collections.ObjectModel;
using System.Windows.Input;

namespace RealEstateApp.ViewModels;

public class SettingsPageViewModel : BaseViewModel
{
    private const string VolumeKey = "TextToSpeech_Volume";
    private const string PitchKey = "TextToSpeech_Pitch";
    private const string LocaleKey = "TextToSpeech_Locale";
    
    private const double DefaultVolume = 0.5;
    private const double DefaultPitch = 1.0;

    private double _volume;
    private double _pitch;
    private Locale _selectedLocale;
    private ObservableCollection<Locale> _locales;

    public SettingsPageViewModel()
    {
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

    private void LoadSettings()
    {
        Volume = Preferences.Default.Get(VolumeKey, DefaultVolume);
        Pitch = Preferences.Default.Get(PitchKey, DefaultPitch);
        
        // Load saved locale
        var savedLocale = Preferences.Default.Get(LocaleKey, string.Empty);
        if (!string.IsNullOrEmpty(savedLocale))
        {
            // We'll set this after locales are loaded
        }
    }

    public void SaveSettings()
    {
        Preferences.Default.Set(VolumeKey, Volume);
        Preferences.Default.Set(PitchKey, Pitch);
        
        if (SelectedLocale != null)
        {
            Preferences.Default.Set(LocaleKey, SelectedLocale.Id);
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

    private async void LoadLocalesAsync()
    {
        try
        {
            var locales = await TextToSpeech.Default.GetLocalesAsync();
            Locales.Clear();
            
            foreach (var locale in locales)
            {
                Locales.Add(locale);
            }

            // Set saved locale or default to first one
            var savedLocale = Preferences.Default.Get(LocaleKey, string.Empty);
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