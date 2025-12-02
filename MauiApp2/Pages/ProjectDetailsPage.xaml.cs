using MauiApp2.ViewModel;
using Taski = MauiApp2.Models.Task;
namespace MauiApp2.Pages;

public partial class ProjectDetailsPage : ContentPage
{
        private ProjectDetailsViewModel _viewModel;
	public ProjectDetailsPage()
	{

        InitializeComponent();
        _viewModel = new ProjectDetailsViewModel();

        BindingContext = new ProjectDetailsViewModel();
    }
    private void OnDragStarting(object sender, DragStartingEventArgs e)
    {
        // Get the TaskItem from the BindingContext of the Frame
        if (sender is Frame frame && frame.BindingContext is Taski task)
        {
            // Store the task reference in the ViewModel
            _viewModel.DraggedTask = task;

            // Set some data for the drag operation (required for drag to work)
            e.Data.Text = task.Name;
        }
    }
}