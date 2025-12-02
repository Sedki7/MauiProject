using MauiApp2.ViewModel;

namespace MauiApp2.Pages;

public partial class AddProjectPage : ContentPage
{
    public AddProjectPage()
    {
        InitializeComponent();
        BindingContext = new AddProjectViewModel(); // attach ViewModel
    }
}
