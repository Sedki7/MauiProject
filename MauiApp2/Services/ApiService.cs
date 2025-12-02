using MauiApp2.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CreateTaskRequest = MauiApp2.Models.CreateTaskRequest;
using Project = MauiApp2.Models.Project;
using Taski = MauiApp2.Models.Task; // Note: Might need to rename if conflicting with System.Threading.Tasks
using User = MauiApp2.Models.User; // Add these using statements


namespace MauiApp2.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:8080/api/") // adjust for your backend
            };
        }

        // =============== USER METHODS ===============

        // GET all users
        public async Task<List<User>> GetUsersAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("users");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<User>>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error (GetUsersAsync): {ex}");
                return null;
            }
        }

        // GET user by id
        public async Task<User?> GetUserByIdAsync(long id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<User>($"users/{id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error (GetUserByIdAsync): {ex}");
                return null;
            }
        }

        // POST create user
        public async Task<User?> CreateUserAsync(CreateUserRequest user)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("users", user);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<User>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error (CreateUserAsync): {ex}");
                return null;
            }
        }

        // PUT update user
        public async Task<User?> UpdateUserAsync(long id, User user)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"users/{id}", user);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<User>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error (UpdateUserAsync): {ex}");
                return null;
            }
        }

        // DELETE user
        public async Task<bool> DeleteUserAsync(long id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"users/{id}");
                response.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error (DeleteUserAsync): {ex}");
                return false;
            }
        }

        // GET projects for a specific user
        public async Task<List<Project>> GetUserProjectsAsync(long userId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"users/{userId}/projects");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<Project>>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error (GetUserProjectsAsync): {ex}");
                return null;
            }
        }

        // =============== TASK METHODS ===============

        // GET all tasks
        public async Task<List<Taski>> GetTasksAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("tasks");
                response.EnsureSuccessStatusCode();
                Console.WriteLine("hehe");
                return await response.Content.ReadFromJsonAsync<List<Taski>>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error (GetTasksAsync): {ex}");
                return null;
            }
        }

        // GET task by id
        public async Task<Taski?> GetTaskByIdAsync(long id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<Taski>($"tasks/{id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error (GetTaskByIdAsync): {ex}");
                return null;
            }
        }

        // POST create task (using CreateTask schema)
        public async Task<Taski?> CreateTaskAsync(CreateTaskRequest createTaskRequest)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Sending CreateTask: {System.Text.Json.JsonSerializer.Serialize(createTaskRequest)}");

                var response = await _httpClient.PostAsJsonAsync("tasks", createTaskRequest);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<Taski>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"API Error (CreateTaskAsync): {ex.Message}");
                return null;
            }
        }

        // PUT update task
        public async Task<Taski?> UpdateTaskAsync(long id, Taski task)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"tasks/{id}", task);
                response.EnsureSuccessStatusCode();

                return await response.Content.ReadFromJsonAsync<Taski>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error (UpdateTaskAsync): {ex}");

                return null;
            }
        }

        // DELETE task
        public async Task<bool> DeleteTaskAsync(long id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"tasks/{id}");
                response.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error (DeleteTaskAsync): {ex}");
                return false;
            }
        }

        // =============== PROJECT METHODS ===============

        // GET all projects
        public async Task<List<Project>> GetProjectsAsync()
        {
            try
            {
                Console.WriteLine($"Requesting URL: {_httpClient.BaseAddress}projects");
                var response = await _httpClient.GetAsync("projects");
                Console.WriteLine($"Response status: {response.StatusCode}");

                var content = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Response content: {content}");

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<Project>>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error: {ex}");
                return null;
            }
        }

        // GET project by id
        public async Task<Project?> GetProjectByIdAsync(long id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<Project>($"projects/{id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error (GetProjectByIdAsync): {ex}");
                return null;
            }
        }

       

        // Alternative: POST create project (using Project model)
        public async Task<Project?> CreateProjectAsync(Project project)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("projects", project);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<Project>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error (CreateProjectAsync): {ex}");
                return null;
            }
        }

        // PUT update project
        public async Task<Project?> UpdateProjectAsync(long id, Project project)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"projects/{id}", project);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<Project>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error (UpdateProjectAsync): {ex}");
                return null;
            }
        }

        // DELETE project 
        public async Task<bool> DeleteProjectAsync(long id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"projects/{id}");
                response.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error (DeleteProjectAsync): {ex}");
                return false;
            }
        }

        // PUT update project contributors
        public async Task<Project?> UpdateProjectContributorsAsync(long id, List<long> contributorIds)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"projects/{id}/contributors", contributorIds);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<Project>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error (UpdateProjectContributorsAsync): {ex}");
                return null;
            }
        }
    }
}