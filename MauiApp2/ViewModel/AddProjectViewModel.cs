using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using User = MauiApp2.Models.User;
using MauiApp2.Services;
using System.Linq;

namespace MauiApp2.ViewModel
{

    public partial class AddProjectViewModel : ObservableObject
    {
        private readonly ApiService _apiService = new();

        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private string description;

        [ObservableProperty]
        private User selectedContributor;

        [ObservableProperty]
        private bool isLoading;

        public ObservableCollection<User> AvailableContributors { get; } = new();
        public ObservableCollection<User> Contributors { get; } = new();

        public AddProjectViewModel()
        {
            // Initialize when ViewModel is created
            Task.Run(async () => await LoadAvailableContributors());
        }

        [RelayCommand]
        public async Task LoadAvailableContributors()
        {
            try
            {
                IsLoading = true;
                var usersResult = await _apiService.GetUsersAsync();

                if (usersResult != null)
                {
                    // Clear and update on main thread
                    await MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        AvailableContributors.Clear();

                        foreach (var user in usersResult)
                        {
                            if (user != null)
                            {
                                AvailableContributors.Add(user);
                            }
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await Shell.Current.DisplayAlert("Error", $"Failed to load users: {ex.Message}", "OK");
                });
                Console.WriteLine($"Error loading users: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        partial void OnSelectedContributorChanged(User value)
        {
            if (value != null && !Contributors.Contains(value))
            {
                Contributors.Add(value);
                // Clear selection after adding
                SelectedContributor = null;
            }
        }

        [RelayCommand]
        void RemoveContributor(User contributor)
        {
            if (contributor != null && Contributors.Contains(contributor))
                Contributors.Remove(contributor);
        }

        [RelayCommand]
        async Task CreateProject()
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(Name))
            {
                await Shell.Current.DisplayAlert("Error", "Please enter a project name", "OK");
                return;
            }

            try
            {
                // Create project using API service
                var newProject = new MauiApp2.Models.Project
                {
                    Name = Name,
                    Description = Description,
                    CreatorId= Contributors[0].Id,
                    Contributors = Contributors.ToList(),
                };

                var createdProject = await _apiService.CreateProjectAsync(newProject);

                if (createdProject != null)
                {
                    await Shell.Current.DisplayAlert("Success", $"Project '{Name}' created!", "OK");
                    await Shell.Current.GoToAsync(".."); // navigate back
                }
                else
                {
                    await Shell.Current.DisplayAlert("Error", "Failed to create project", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Failed to create project: {ex.Message}", "OK");
            }
        }

        [RelayCommand]
        async Task Cancel()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}