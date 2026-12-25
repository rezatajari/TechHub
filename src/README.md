# TechHub

Personal offline invoice app for TechHub (Windows first, Blazor Hybrid + WPF).

## Current status
F0 Foundation, F1 Settings, F2 Categories, and F3 Services are done.
Bootstrap 5.3 RTL, SQLite, and real pages (`سرویس‌ها`, `دسته‌بندی‌ها`, `تنظیمات`) are ready.

## UI
- Bootstrap 5.3.9 **RTL** (local file: `TechHub.UI/wwwroot/lib/bootstrap/bootstrap.rtl.min.css`)
- App theme + shell sizes: `TechHub.UI/wwwroot/css/techhub.css`
- No CDN, no Node/npm build step

## Database
SQLite file: `%LOCALAPPDATA%\TechHub\techhub.db` (created automatically on start).

To add a migration after changing entities:
```powershell
dotnet ef migrations add <Name> --project TechHub.Data --output-dir Infrastructure/Migrations
```

## Projects
- `TechHub.Desktop` - WPF Blazor Hybrid host (window + DI only)
- `TechHub.UI` - Razor components in `Features/<Name>`, Bootstrap and styles (reusable for future web)
- `TechHub.Data` - Feature folders (`Features/<Name>` = entity + logic) + `Infrastructure` (DbContext, migrations)

## Run
```powershell
dotnet run --project TechHub.Desktop/TechHub.Desktop.csproj
```

## Build
```powershell
dotnet build TechHub.slnx
```

## Docs
See `doc/roadmap.md`, `doc/task-board.md`, `doc/architecture.md`, `doc/decisions.md`.
