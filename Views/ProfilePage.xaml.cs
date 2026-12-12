using examen2_JulioRomero.Models;
using examen2_JulioRomero.Services;

namespace examen2_JulioRomero.Views;

public partial class ProfilePage : ContentPage
{
    public ProfilePage(User user)
    {
        InitializeComponent();
        BindingContext = user;
    }

    async Task ShowPhoto(FileResult? file)
    {
        if (file == null) return;
        var path = Path.Combine(FileSystem.CacheDirectory, Guid.NewGuid() + Path.GetExtension(file.FileName));
        using (var source = await file.OpenReadAsync()) using (var target = File.Create(path)) await source.CopyToAsync(target);
        Photo.Source = ImageSource.FromFile(path);
    }

    async void Camera(object s, EventArgs e)
    {
        try
        {
            if (await Permissions.RequestAsync<Permissions.Camera>() != PermissionStatus.Granted)
            {
                await DisplayAlertAsync("Permiso", "Permiso de cámara denegado.", "OK");
                return;
            }
            if (! MediaPicker.Default.IsCaptureSupported) throw new InvalidOperationException("Cámara no disponible.");
            await ShowPhoto(await MediaPicker.Default.CapturePhotoAsync());
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Cámara", ex.Message, "OK");
        }
    }

    async void Gallery(object s, EventArgs e)
    {
        try
        {
            await ShowPhoto(await MediaPicker.Default.PickPhotoAsync());
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Galería", ex.Message, "OK");
        }
    }

    async void Location(object s, EventArgs e)
    {
        try
        {
            if (await Permissions.RequestAsync<Permissions.LocationWhenInUse>() != PermissionStatus.Granted)
            {
                await DisplayAlertAsync("Permiso", "Permiso de ubicación denegado.", "OK");
                return;
            }
            var location = await Geolocation.Default.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(20)));
            Coordinates.Text = location == null? "Ubicación no disponible." : $"Latitud: {location.Latitude:F6}\nLongitud: {location.Longitude:F6}";
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ubicación", ex.Message, "OK");
        }
    }

    async void Users(object s, EventArgs e)
    {
        try
        {
            await Navigation.PushAsync(new UsersPage(await ApiService.Users()));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Aviso", ex.Message, "OK");
        }
    }

    async void Logout(object s, EventArgs e)
    {
        ApiService.Logout();
        await Navigation.PushAsync(new LoginPage());
        Navigation.RemovePage(this);
    }
}
