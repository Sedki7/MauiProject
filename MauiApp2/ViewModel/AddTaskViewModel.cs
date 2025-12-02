using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp2.Services;
using Microsoft.Maui.ApplicationModel;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Project = MauiApp2.Models.Project;
using Taski = MauiApp2.Models.Task;
using CreateTaskRequest = MauiApp2.Models.CreateTaskRequest;
using User = MauiApp2.Models.User;

namespace MauiApp2.ViewModel
{
    [QueryProperty("ProjectId", "ProjectId")]
    public partial class AddTaskViewModel : ObservableObject
    {
        private readonly ApiService _apiService = new();

        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private string description;

        [ObservableProperty]
        private string status;

        [ObservableProperty]
        private User assignedUser;

        [ObservableProperty]
        private Project selectedProject;

        // Query property to get the project ID from navigation
        [ObservableProperty]
        private string projectId;

        partial void OnProjectIdChanged(string value)
        {
            if (!string.IsNullOrEmpty(value))
            { 
                // Remove Task.Run and call directly
                LoadProjectData();
            }
        }

        public ObservableCollection<User> AvailableUsers { get; } = new();

        public ObservableCollection<string> StatusOptions { get; } =
            new ObservableCollection<string> { "TODO", "INPROGRESS", "DONE", "CANCELED" };

        [RelayCommand]
        public async Task LoadProjectData()
        {
            try
            {
                // Load users
                var users = await _apiService.GetUsersAsync();
                if (users != null)
                {
                    await MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        AvailableUsers.Clear();
                        foreach (var user in users)
                        {
                            AvailableUsers.Add(user);
                        }
                    });
                }

                // Load the specific project by ID
                if (!string.IsNullOrEmpty(ProjectId) && long.TryParse(ProjectId, out long projectId))
                {
                    var project = await _apiService.GetProjectByIdAsync(projectId);
                    if (project != null)
                    {
                        await MainThread.InvokeOnMainThreadAsync(() =>
                        {
                            SelectedProject = project;
                        });
                    }
                    else
                    {
                        await MainThread.InvokeOnMainThreadAsync(async () =>
                        {
                            await Shell.Current.DisplayAlert("Error", "Project not found", "OK");
                            await Shell.Current.GoToAsync("..");
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await Shell.Current.DisplayAlert("Error", $"Failed to load data: {ex.Message}", "OK");
                });
            }
        }

        [RelayCommand]
        async Task CreateTask()
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(Name))
            {
                await Shell.Current.DisplayAlert("Error", "Please enter a task name", "OK");
                return;
            }

            if (SelectedProject == null)
            {
                await Shell.Current.DisplayAlert("Error", "Project not found", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(Status))
            {
                await Shell.Current.DisplayAlert("Error", "Please select a status", "OK");
                return;
            }

            try
            {
                // Create request object matching backend DTO
                var createTaskRequest = new CreateTaskRequest
                {
                    Name = Name,
                    Description = Description,
                    Status = Status,
                    ProjectId = SelectedProject.Id,
                    AssignedToId = AssignedUser?.Id // Send only the ID, not the full object
                };

                System.Diagnostics.Debug.WriteLine($"Creating task: {System.Text.Json.JsonSerializer.Serialize(createTaskRequest)}");

                // Send to API
                var createdTask = await _apiService.CreateTaskAsync(createTaskRequest);

                if (createdTask != null)
                {
                    await Shell.Current.DisplayAlert("Success", $"Task '{Name}' created!", "OK");
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await Shell.Current.DisplayAlert("Error", "Failed to create task", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Failed to create task: {ex.Message}", "OK");
            }
        }
        [RelayCommand]
        async Task Cancel()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}