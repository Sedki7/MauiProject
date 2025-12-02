using MauiApp2.ViewModel;

namespace MauiApp2.Pages;

public partial class RegisterPage : ContentPage
{
    public RegisterPage()
    {
        InitializeComponent();
        BindingContext = new RegisterViewModel(); 
    }
}
