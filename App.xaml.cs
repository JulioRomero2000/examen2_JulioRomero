using examen2_JulioRomero.Views;

namespace examen2_JulioRomero;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState) => new(new NavigationPage(new LoginPage()) { BarBackgroundColor = Color.FromArgb("#174B69"), BarTextColor = Colors.White });
}
