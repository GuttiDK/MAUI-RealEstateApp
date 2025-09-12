using RealEstateApp.Services;

namespace RealEstateApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState activationState)
    {
        var shell = new AppShell();
        
        // Start with login page as default
        shell.CurrentItem = shell.Items.FirstOrDefault(item => item.Route == "login");
        
        return new Window(shell);
    }
}
