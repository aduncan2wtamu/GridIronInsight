# GridIron Insight

A comprehensive football team management system built with ASP.NET Core.

## Features

- **Team Management**: Create and manage football teams with rosters
- **Player Management**: Track player information, positions, and jersey numbers
- **Game Tracking**: Record game results, scores, and matchup details
- **Statistics**: Season and per-game player performance tracking
- **Analytics**: Interactive charts and performance visualizations
- **Awards System**: Automated MVP and player recognition
- **Reports**: Advanced reporting and data export capabilities

## Getting Started

### Prerequisites
- .NET 9.0 SDK
- SQLite (included)

### Installation

1. Clone the repository
```bash
git clone https://github.com/aduncan2wtamu/GridIronInsight.git
cd GridIronInsight/GridIronInsight.App
```

2. Run the application
```bash
dotnet run
```

3. Open your browser and navigate to `http://localhost:5030`

## Usage

The application includes sample data with teams, players, and games. Navigate through the menu to:

- **Teams**: Manage team information and rosters
- **Players**: Add/edit player details and view profiles
- **Games**: Track game results and schedules
- **Statistics**: View season stats and game-by-game performance
- **Analytics**: Interactive performance charts and team comparisons
- **Awards**: MVP calculations and player recognition
- **Reports**: Export data and view detailed analytics

## Technology Stack

- **Backend**: ASP.NET Core 9.0, Entity Framework Core
- **Database**: SQLite
- **Frontend**: Razor Pages, Bootstrap 5, Chart.js
- **Icons**: Font Awesome

## Database

The application uses Entity Framework migrations. The database is automatically created and seeded with sample data on first run.

## API Endpoints

The application includes REST API endpoints for:
- `/api/reports/mvp-calculator` - MVP candidate calculations
- `/api/reports/team/{id}/season-summary` - Team performance reports
- `/api/reports/export/csv/teams` - CSV data export

## Contributing

This is a student project for Advanced Business Programming 2 (ABP2).

## License

Educational use only.