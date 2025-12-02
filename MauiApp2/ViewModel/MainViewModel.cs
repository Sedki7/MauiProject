using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp2.Pages;
using System.Collections.ObjectModel;
using MauiApp2.Services;
using Project = MauiApp2.Models.Project;
using Microsoft.Maui.ApplicationModel;

namespace MauiApp2.ViewModel
{
    [QueryProperty(nameof(UserId), "UserId")]
    [QueryProperty(nameof(UserName), "UserName")]
    public partial class MainViewModel : ObservableObject
    {
        private readonly ApiService _apiService = new();

        [ObservableProperty]
        private ObservableCollection<Project> projects = new();

        [ObservableProperty]
        private string userName;

        [ObservableProperty]
        private long userId;

        [ObservableProperty]
        private bool isLoading;

        // This gets called when properties are set via QueryProperty
        partial void OnUserIdChanged(long value)
        {
            LoadUserProjects();
        }

        partial void OnUserNameChanged(string value)
        {
            // You can handle user name change here if needed
        }

        [RelayCommand]
        public async Task LoadUserProjects()
        {
            if (IsLoading) return; 

            IsLoading = true;

            try
            {
                Console.WriteLine($"Loading projects for user ID: {UserId}");

                var result = await _apiService.GetProjectsAsync();
                Console.WriteLine($"API returned {result?.Count ?? 0} projects");

                if (result != null && result.Any())
                {
                    await MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        Projects.Clear();
                        foreach (var project in result)
                        {
                            if (project.Contributors.Any((c)=>c.Id == userId))
                            {

                            Projects.Add(project);
                            }
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading projects: {ex.Message}");
                await Shell.Current.DisplayAlert("Error",
                    $"Failed to load projects: {ex.Message}", "OK");
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        async Task NavigateToAddProject()
        {
            await Shell.Current.GoToAsync($"{nameof(AddProjectPage)}?UserId={UserId}");
        }

        [RelayCommand]
        async Task NavigateToProjectDetails(Project project)
        {
            if (project == null) return;
            await Shell.Current.GoToAsync($"{nameof(ProjectDetailsPage)}?ProjectId={project.Id}");
        }

        [RelayCommand]
        async Task Logout()
        {
            await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
        }
    }
}