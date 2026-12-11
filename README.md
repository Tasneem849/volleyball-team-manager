# VBOS — Volleyball Operating System

VBOS is a Windows desktop application for organizing a volleyball team. The project is being built incrementally, with the player roster as its first working area and data models and services laying the groundwork for training and player development features.

## Current status

The player management screen is implemented. The app can:

- View and search the player roster by name or nickname.
- Add and edit player details, including position, jersey number, birth date, and join date.
- Activate or deactivate players.
- Show active, inactive, and total player counts.
- Validate required names, future birth dates, date order, and duplicate jersey numbers among active players.

The project also includes data models and service-layer foundations for training slots, practices, attendance, drills, and skill assessments. The corresponding navigation items are currently placeholders; those workflows are not yet available in the app interface. Player schedule exceptions have a model and database mapping, while their service is not implemented yet.

## Technology

- C# and WPF for the Windows desktop interface
- .NET 10
- Entity Framework Core 10 with SQLite
- Nullable reference types and implicit usings enabled

## Requirements

- Windows
- The .NET 10 SDK
- The .NET Entity Framework Core command-line tool (`dotnet-ef`) to create or update the local database

To install `dotnet-ef` if it is not already available:

```powershell
dotnet tool install --global dotnet-ef
```

## Run locally

Clone the repository and move into the project directory:

```powershell
git clone https://github.com/Tasneem849/volleyball-team-manager.git
cd volleyball-team-manager
```

Apply the Entity Framework migrations to create the database, then run the app:

```powershell
dotnet ef database update
dotnet run --project VBOS.csproj
```

You can also open `VBOS.csproj` in a version of Visual Studio that supports .NET 10 and run the project there. Apply the migrations from the project directory before the first launch.

## Data storage

VBOS stores its SQLite database at:

```text
%LOCALAPPDATA%\VBOS\vbos.db
```

The database is created and updated through the EF Core migrations in the `Migrations` directory. The database file is local to the Windows user and is not included in the repository.

## Project layout

```text
VBOS.csproj       WPF project configuration and package references
App.xaml          Application startup resources
MainWindow.xaml   Main application window and player roster interface
Data/             EF Core database context and factory
Models/           Player, training, practice, attendance, and assessment entities
Enums/            Status, level, difficulty, and category values
Services/         Player, training slot, assessment, and level calculation logic
Migrations/       SQLite schema history managed by EF Core
```

## Development notes

The app currently opens on the player roster. The sidebar also displays planned sections for the dashboard, training schedules, practices, attendance, skills and assessments, performance, reports, and settings. These entries indicate the intended direction of the project; they should not be considered completed features yet.

The project is under active development. Setup, run, and feature details may change as the application grows.
