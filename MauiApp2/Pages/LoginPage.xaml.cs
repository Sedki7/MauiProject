using MauiApp2.ViewModel;
namespace MauiApp2.Pages;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
        BindingContext = new LoginViewModel(); 
    }
   }