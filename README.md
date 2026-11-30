# Fitness Tracker

A full-stack fitness tracking web application built with C#, Blazor, ASP.NET Core, Entity Framework Core, and PostgreSQL. Designed to simplify exercise discovery, workout planning, and fitness progress tracking.

## Current Features

- Exercise library containing 876 exercises with demonstration images.
- Exercise instructions and targeted muscle groups.
- Case-insensitive exercise searching using LINQ.
- Pagination to reduce rendering workload.
- Creation and retrieval of workout records.
- Persistent PostgreSQL database storage.
- Weight and repetition entry interface (in development).

## Technology Stack

| Technology | Purpose |
|---|---|
| C# / .NET 10 | Application development |
| Blazor | Interactive user interface |
| ASP.NET Core | Application hosting |
| Entity Framework Core | Database management |
| PostgreSQL | Persistent data storage |
| LINQ | Searching and pagination |
| Docker Compose | Database containerization |
| JSON | Exercise dataset |
| HTML & CSS | Interface design |

## Architecture

The application separates exercise data, business logic, presentation,
and persistent workout storage.

```mermaid
flowchart TD
    A[Blazor Components] --> B[Exercise Service]
    A --> C[Entity Framework Core]
    B --> D[JSON Exercise Dataset]
    C --> E[(PostgreSQL Database)]
```

## Project Structure

| Directory | Responsibility |
|---|---|
| Components/ | Razor pages and UI components |
| Models/ | Application data models |
| Services/ | Exercise data retrieval |
| Data/ | Database context and exercise dataset |
| Migrations/ | Database schema migrations |
| wwwroot/ | CSS, images, and static assets |

## Getting Started

### Prerequisites

- .NET 10 SDK
- Docker and Docker Compose
- Entity Framework Core CLI

### Installation

Clone the repository:

```bash
git clone https://github.com/OnariRomain1/Fitness_Tracker.git
cd Fitness_Tracker
```

Start the PostgreSQL container:

```bash
docker compose up -d
```

Restore dependencies and apply database migrations:

```bash
dotnet restore
dotnet ef database update
```

Run the application:

```bash
dotnet run
```

## Development Roadmap

- [x] PostgreSQL database integration
- [x] Exercise dataset integration
- [x] Exercise library interface
- [x] Exercise search functionality
- [x] Exercise pagination
- [x] Workout creation and persistence
- [ ] Exercise filtering by muscle group and equipment
- [ ] Weight, repetition, and set tracking
- [ ] Custom workout routines
- [ ] Workout history
- [ ] Personal records
- [ ] Progress visualization
- [ ] User authentication
- [ ] Automated testing

## Project Status

Currently in active development.

## Author

[Onari Romain](https://github.com/OnariRomain1)
