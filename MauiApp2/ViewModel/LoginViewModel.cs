using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp2.Pages;
using MauiApp2.Services;
using User = MauiApp2.Models.User;
using System.Collections.ObjectModel;
using Microsoft.Maui.ApplicationModel;

namespace MauiApp2.ViewModel
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly ApiService _apiService = new();
        private ObservableCollection<User> _allUsers = new();

        [ObservableProperty]
        private string email;

        [ObservableProperty]
        private string password;

        [ObservableProperty]
        private bool isLoading = false;

        [ObservableProperty]
        private User loggedInUser; // Store the logged-in user

        public LoginViewModel()
        {
            // Load all users when ViewModel is created
            LoadAllUsers();
        }

        private async void LoadAllUsers()
        {
            try
            {
                var users = await _apiService.GetUsersAsync();
                if (users != null)
                {
                    _allUsers.Clear();
                    foreach (var user in users)
                    {
                        _allUsers.Add(user);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading users: {ex.Message}");
            }
        }

        [RelayCommand]
        async Task Login()
        { 
            if (IsLoading) return;

            // Validate inputs
            if (string.IsNullOrWhiteSpace(Email))
            {
                await Shell.Current.DisplayAlert("Error", "Please enter your email", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                await Shell.Current.DisplayAlert("Error", "Please enter your password", "OK");
                return;
            }

            IsLoading = true;

            try
            {
                // Check if any user matches the credentials
                var matchingUser = _allUsers.FirstOrDefault(u =>
                    u.Email?.Equals(Email.Trim(), StringComparison.OrdinalIgnoreCase) == true &&
                    u.Password == Password);

                if (matchingUser != null)
                {
                    // Navigate with query parameters
                    await Shell.Current.GoToAsync($"{nameof(MainPage)}?UserId={matchingUser.Id}&UserName={Uri.EscapeDataString(matchingUser.Name)}");
                }
                else
                {
                    await Shell.Current.DisplayAlert("Login Failed",
                        "Invalid email or password", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error",
                    $"Login failed: {ex.Message}", "OK");
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        async Task NavigateToRegister()
        {
            await Shell.Current.GoToAsync(nameof(RegisterPage));
        }
    }
}