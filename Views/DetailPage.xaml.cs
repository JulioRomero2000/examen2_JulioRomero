using examen2_JulioRomero.Models;
using examen2_JulioRomero.Services;

namespace examen2_JulioRomero.Views;

public partial class DetailPage : ContentPage
{
    public DetailPage(User user)
    {
        InitializeComponent();
        BindingContext = user;
    }
}
