# Project & Task Manager: .NET MAUI app 📱

A cross-platform mobile and desktop client for managing projects and tasks, built with .NET MAUI and the MVVM pattern. It talks to the REST API in [Backend-Spring-for-MAUI-Project](https://github.com/Sedki7/Backend-Spring-for-MAUI-Project).

## Features

- Register and log in
- List your projects and open a project's details
- Create projects and add tasks to them

## Tech stack

C# · .NET 8 MAUI (Android, iOS, macOS Catalyst, Windows) · XAML · CommunityToolkit.Mvvm · HttpClient + System.Net.Http.Json

## Project structure

```
MauiApp2/
├── Models/       # User, Project, Task and request DTOs
├── Pages/        # Login, Register, AddProject, AddTask, ProjectDetails (XAML)
├── ViewModel/    # One view model per page (MVVM)
└── Services/     # ApiService: calls the Spring Boot REST API
```

## Run locally

1. Start the Spring Boot backend (it listens on `http://localhost:8080`).
2. Open `MauiApp2.sln` in Visual Studio 2022 with the .NET MAUI workload installed.
3. Pick a target (Windows, or an Android emulator) and run. Change the base address in `Services/ApiService.cs` if your backend runs elsewhere.
