using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp2.Pages;
using System.Collections.ObjectModel;
using MauiApp2.Services;
using Taski = MauiApp2.Models.Task;
using Projecti = MauiApp2.Models.Project;

namespace MauiApp2.ViewModel
{
    [QueryProperty("ProjectId", "ProjectId")]
    public partial class ProjectDetailsViewModel : ObservableObject
    {
        private readonly ApiService _apiService = new();

        [ObservableProperty]
        private Projecti thisProject;

        [ObservableProperty]
        private string projectId;

        partial void OnProjectIdChanged(string value)
        {
            // When ProjectId is set via QueryProperty, load the project
            if (!string.IsNullOrEmpty(value))
            {
                Task.Run(async () => await LoadProject());
            }
        }

        [ObservableProperty]
        private string projectTitle;

        [ObservableProperty]
        private string projectDescription;

        public ObservableCollection<Taski> TasksTodo { get; } = new();
        public ObservableCollection<Taski> TasksInProgress { get; } = new();
        public ObservableCollection<Taski> TasksDone { get; } = new();
        public ObservableCollection<Taski> TasksCanceled { get; } = new();

        public Taski DraggedTask { get; set; }

        [RelayCommand]
        public async Task LoadProject()
        {
            try
            {
                if (string.IsNullOrEmpty(projectId))
                    return;

                var projectResult = await _apiService.GetProjectByIdAsync(long.Parse(projectId));

                if (projectResult != null)
                {
                    ThisProject = projectResult;
                    ProjectTitle = projectResult.Name; // Assuming there's a Name property
                    ProjectDescription = projectResult.Description; // Assuming there's a Description property
                }
                else
                {
                    Console.WriteLine("Project Result is null!");
                }

                // Clear existing tasks
                TasksTodo.Clear();
                TasksInProgress.Clear();
                TasksDone.Clear();
                TasksCanceled.Clear();

                var tasksResult = await _apiService.GetTasksAsync();
                Console.WriteLine("my comment hehe data: ", tasksResult);
                if (tasksResult != null)
                {
                    foreach (var task in tasksResult)
                    {
                        if (task != null && task.Project?.Id == long.Parse(projectId))
                        {
                            // Use null-conditional operator for safety
                            switch (task.Status)
                            {
                                case "TODO":
                                    TasksTodo.Add(task);
                                    break;
                                case "INPROGRESS":
                                    TasksInProgress.Add(task);
                                    break;
                                case "DONE":
                                    TasksDone.Add(task);
                                    break;
                                default:
                                    TasksCanceled.Add(task);
                                    break;
                            }
                        }
                    }
                }
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading projects: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        [RelayCommand]
        void StartDrag(Taski task)
        {
            DraggedTask = task;
        }

        [RelayCommand]
        async Task DropTodo()
        {
            await MoveTask(DraggedTask, TasksTodo, "TODO");
        }

        [RelayCommand]
        async Task DropInProgress()
        {
            await MoveTask(DraggedTask, TasksInProgress, "INPROGRESS");
        }

        [RelayCommand]
        async Task DropDone()
        {
            await MoveTask(DraggedTask, TasksDone, "DONE");
        }

        [RelayCommand]
        async Task DropCanceled()
        {
            await MoveTask(DraggedTask, TasksCanceled, "CANCELED");
        }

        [RelayCommand]
        async Task AddTask()
        {
            await Shell.Current.GoToAsync($"{nameof(AddTaskPage)}?ProjectId={ProjectId}");
        }

        [RelayCommand]
        async Task TaskDescrption(Taski taskItem)
        {
            await Application.Current.MainPage.DisplayAlert(taskItem.Name, taskItem.Description + $"\nContbuters: {taskItem.AssignedTo.Name}", "OK");

        }

        private async Task MoveTask(Taski task, ObservableCollection<Taski> targetList, string newStatus)
        {
            if (task == null) return;
            // Remove from all lists
            TasksTodo.Remove(task);
            TasksInProgress.Remove(task);
            TasksDone.Remove(task);
            TasksCanceled.Remove(task);

            // Add to target list
            targetList.Add(task);

            // Update task status if needed
            if (task.Status != newStatus)
            {
                System.Diagnostics.Debug.WriteLine("hello ", task.Status);
                task.Status = newStatus;
                System.Diagnostics.Debug.WriteLine("hello ", task.Status);

                await _apiService.UpdateTaskAsync(task.Id, task);
               
            }

            // Clear dragged task reference
            DraggedTask = null;
        }
    }
}