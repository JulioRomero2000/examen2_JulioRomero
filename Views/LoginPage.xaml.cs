using examen2_JulioRomero.Models;
using examen2_JulioRomero.Services;

namespace examen2_JulioRomero.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    async void Login(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Username.Text) || string.IsNullOrWhiteSpace(Password.Text))
        {
            await DisplayAlertAsync("Aviso", "Ingrese usuario y contraseña.", "OK");
            return;
        }
        LoginButton.IsEnabled = false;
        Busy.IsVisible = Busy.IsRunning = true;
        try
        {
            await ApiService.Login(Username.Text.Trim(), Password.Text);
            var user = await ApiService.Profile();
            Password.Text = "";
            await Navigation.PushAsync(new ProfilePage(user));
            Navigation.RemovePage(this);
        }
        catch (Exception ex)
        {
            ApiService.Logout();
            await DisplayAlertAsync("Aviso", ex.Message, "OK");
        }
        finally
        {
            LoginButton.IsEnabled = true;
            Busy.IsVisible = Busy.IsRunning = false;
        }
    }
}
