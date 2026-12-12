using examen2_JulioRomero.Models;
using examen2_JulioRomero.Services;

namespace examen2_JulioRomero.Views;

public partial class UsersPage : ContentPage
{
    public UsersPage(List<User> users)
    {
        InitializeComponent();
        Listing.ItemsSource = users;
    }

    async void Selected(object s, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is User user)
        {
            Listing.SelectedItem = null;
            await Navigation.PushAsync(new DetailPage(user));
        }
    }
}
