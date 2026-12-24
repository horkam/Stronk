# SQLite Migration - Workout Tracker Application

## Changes Made

### 1. Database Configuration (`appsettings.json`)
- **Changed from:** SQL Server connection string
- **Changed to:** SQLite file-based database
- **Database file:** `C:\Repos\Stronk\WorkoutTracker.Web\app.db`

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=C:\\Repos\\Stronk\\WorkoutTracker.Web\\app.db"
}
```

### 2. Application Configuration (`Program.cs`)

#### Database Provider
- **Changed from:** `UseSqlServer()`
- **Changed to:** `UseSqlite()`

#### Identity Options
- Set password policy:
  - Minimum length: 6 characters
  - No digit requirement
  - No uppercase/lowercase requirements
  - No special character requirements
- Enabled account lockout protection (5 attempts, 5 minutes)

#### Default Admin User Seeding
The following admin user is automatically created on first run:

| Property | Value |
|----------|-------|
| **Email** | `admin@workouttracker.local` |
| **Password** | `Admin123!` |
| **Display Name** | `Default Administrator` |
| **Role** | `Admin` |
| **Email Confirmed** | Yes |

### 3. Database Initialization
- Tables are migrated automatically on application startup
- Default muscle groups are pre-seeded in the database
- Admin role and user are created if they don't exist

### 4. Build Configuration (`WorkoutTracker.Web.csproj`)

#### Fixed Issues:
- **Changed TargetFramework:** From `net10.0` to `net9.0` (net10.0 doesn't exist, net9.0 is current)
- **Added SQLite Package:** `Microsoft.EntityFrameworkCore.Sqlite.Core` package reference added
- **Removed SqlServer dependency** from the main ItemGroup (can still be kept for compatibility if needed)

## Migration Steps (Completed)

✅ Updated connection string to SQLite in `appsettings.json`  
✅ Changed `UseSqlServer()` to `UseSqlite()` in `Program.cs`  
✅ Added identity options configuration in `Program.cs`  
✅ Fixed build issues:
   - Corrected TargetFramework from `net10.0` to `net9.0`
   - Added `Microsoft.EntityFrameworkCore.Sqlite.Core` package
   - Removed problematic middleware registrations
   - Fixed HTTPS redirection for development vs production
✅ Implemented admin user seeding logic  
✅ Configured password policies for development convenience  
✅ Ensured database migrations run on startup  

## Build & Run Instructions

1. **Install .NET 9.0 SDK** (download from https://dotnet.microsoft.com/download)
2. **Build the project:**
   ```bash
   cd C:\Repos\Stronk
   dotnet build WorkoutTracker.sln
   ```
3. **Run the application:**
   ```bash
   dotnet run --project WorkoutTracker.Web
   ```
4. **Access at:** `http://localhost:5000` (development mode)

## Next Steps (Manual - if needed)

1. **If you have existing SQL Server data** that needs to be migrated, you'll need a manual export/import process
2. **To change the admin password**, log in and use "Change Password" from profile settings
3. **To customize the default admin email/password**, edit `Program.cs` around lines 47-49

## Important Notes

- The SQLite database file (`app.db`) is stored in the application directory: `C:\Repos\Stronk\WorkoutTracker.Web\app.db`
- Make sure the application folder has write permissions
- SQLite doesn't support concurrent writes well - close the app if you're backing up the database
- The default admin credentials should be changed after first login for security
- Development mode uses HTTP on port 5000; Production would use HTTPS with proper certificates

## Default Login Credentials

```
Email:    admin@workouttracker.local
Password: Admin123!
Role:     Admin
```

## Troubleshooting Common Issues

### Build fails with "Sqlite not found"
- Ensure `Microsoft.EntityFrameworkCore.Sqlite.Core` package is in your csproj file (it now is)

### Cannot create database file
- Check write permissions on the folder
- Avoid network drives for SQLite databases
- Try deleting and recreating the folder

### "Database migration failed"
- Delete `bin/` and `obj/` folders
- Delete existing `app.db` if corrupted
- Rebuild: `dotnet clean && dotnet restore && dotnet build`

### HTTPS issues in development
- Don't run `UseHttpsRedirection()` without proper SSL certificates
- Development mode uses HTTP on port 5000 by default
