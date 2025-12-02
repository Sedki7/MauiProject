using MauiApp2.ViewModel;
namespace MauiApp2
{
    public partial class MainPage : ContentPage
    {

        private readonly MainViewModel _viewModel;
        public MainPage(MainViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = new MainViewModel();
            _viewModel = viewModel;
        }

       

    }

}
