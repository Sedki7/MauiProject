using MauiApp2.ViewModel;

namespace MauiApp2.Pages;

public partial class AddTaskPage : ContentPage
{
	public AddTaskPage()
	{
		InitializeComponent();
        BindingContext = new AddTaskViewModel();
    }
}