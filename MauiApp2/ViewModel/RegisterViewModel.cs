using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp2.Pages;
using MauiApp2.Services;
using User = MauiApp2.Models.CreateUserRequest;
using Microsoft.Maui.ApplicationModel;

namespace MauiApp2.ViewModel
{
    public partial class RegisterViewModel : ObservableObject
    {
        private readonly ApiService _apiService = new();

        [ObservableProperty]
        private string email;

        [ObservableProperty]
        private string username;

        [ObservableProperty]
        private string password;

        [ObservableProperty]
        private string confirmPassword;

        [ObservableProperty]
        private bool isLoading;

        [RelayCommand]
        async Task Register()
        {
            if (IsLoading) return;

            // Validate inputs
            if (string.IsNullOrWhiteSpace(Email))
            {
                await Shell.Current.DisplayAlert("Error", "Please enter your email", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(Username))
            {
                await Shell.Current.DisplayAlert("Error", "Please enter your username", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                await Shell.Current.DisplayAlert("Error", "Please enter your password", "OK");
                return;
            }

            if (Password != ConfirmPassword)
            {
                await Shell.Current.DisplayAlert("Error", "Passwords do not match", "OK");
                return;
            }

            if (Password.Length < 6)
            {
                await Shell.Current.DisplayAlert("Error", "Password must be at least 6 characters", "OK");
                return;
            }

            IsLoading = true;

            try
            {
                // Check if user already exists
                var existingUsers = await _apiService.GetUsersAsync();
                if (existingUsers != null && existingUsers.Any(u =>
                    u.Email?.Equals(Email, StringComparison.OrdinalIgnoreCase) == true))
                {
                    await Shell.Current.DisplayAlert("Error",
                        "User with this email already exists", "OK");
                    return;
                }

                // Create new user object
                var newUser = new User
                {
                    Name = Username,
                    Email = Email,
                    Password = Password,
                    ImageUrl = null // Optional: Set a default image URL
                };

                // Send registration request to API
                var createdUser = await _apiService.CreateUserAsync(newUser);

                if (createdUser != null)
                {
                    await Shell.Current.DisplayAlert("Success",
                        $"Account created successfully for {Username}!", "OK");

                    // Automatically login after registration
                    await Shell.Current.GoToAsync($"{nameof(MainPage)}?UserId={createdUser.Id}&UserName={Uri.EscapeDataString(createdUser.Name)}");
                }
                else
                {
                    await Shell.Current.DisplayAlert("Error",
                        "Registration failed. Please try again.", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error",
                    $"Registration failed: {ex.Message}", "OK");
            } 
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        async Task NavigateToLogin()
        {
            await Shell.Current.GoToAsync("///LoginPage");
        }
    }
}