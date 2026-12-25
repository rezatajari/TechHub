# TechHub - Architecture (Simple)

## Goal
Keep the app simple now, but ready for future web.

## Project structure (small)

- `TechHub.Desktop` (WPF Blazor Hybrid host)  
  Windows app start point. WebView host. Dependency Injection setup.

- `TechHub.UI` (Razor Class Library)  
  Pages, components, layout, CSS, print styles. Reusable UI.

- `TechHub.Data` (Class Library)  
  Entities, EF Core DbContext, services, validation, backup/restore.

## Why no Domain project now?
- App is small (about 10 pages).
- One developer / personal use.
- Less projects = easier to understand and faster to build.
- We can split later if app grows (YAGNI).

## Why no Repository interfaces now?
- Only one data source now: SQLite.
- EF Core already gives a clean data access layer.
- Extra interfaces add code without real value now.
- If later we need web storage or second implementation, we can add interfaces at that point.

## Dependency direction (simple)

`TechHub.Desktop` -> `TechHub.UI` + `TechHub.Data`  
`TechHub.UI` -> `TechHub.Data` (for models/services)  
`TechHub.Data` -> (no project dependency)

This is simple and good for a mini app.

## Folder plan (business / feature based)

Each business feature has one folder name in `TechHub.Data` (entity + logic)
and the same name in `TechHub.UI` (Razor page). WPF stays a thin shell.

```text
src/
  doc/
    roadmap.md
    task-board.md
    architecture.md
    decisions.md

  TechHub.slnx

  TechHub.Desktop/                 # WPF + Blazor Hybrid host (Windows first)
    App.xaml
    App.xaml.cs                    # DI + DB init only
    MainWindow.xaml
    wwwroot/
      index.html

  TechHub.UI/                      # Reusable Razor UI
    Components/
      Layout/
        MainLayout.razor
    Features/
      Categories/
        CategoriesPage.razor
      Settings/
        SettingsPage.razor
    wwwroot/
      css/techhub.css
      lib/bootstrap/bootstrap.rtl.min.css
    _Imports.razor
    App.razor                      # Router

  TechHub.Data/                    # Data + business logic
    Infrastructure/                # Shared DB plumbing only
      AppDbContext.cs
      AppDbContextFactory.cs
      DatabaseInitializer.cs
      TechHubPaths.cs
      Migrations/
    Features/
      Categories/
        Category.cs
        CategoryService.cs
      Settings/
        AppSettings.cs
        SettingsService.cs
```

## Vertical slice rule (feature based)

For each feature we build in this order:
1. **DB**: entity/table/config/migration inside `TechHub.Data/Features/<Feature>`
2. **Logic**: service + validation + rules in the same folder
3. **UI**: page/component/form/list inside `TechHub.UI/Features/<Feature>`
4. **Check**: build + run the app (no written scenario tests)

Example (Customers):
- DB: `TechHub.Data/Features/Customers/Customer.cs` + DbSet + migration
- Logic: `TechHub.Data/Features/Customers/CustomerService.cs`
- UI: `TechHub.UI/Features/Customers/CustomersPage.razor` + menu item

## Future web plan (without rewrite)

Because UI is in `TechHub.UI`:
- We can add `TechHub.Web` (Blazor WASM) later.
- Reuse pages/components/styles.
- Reuse many models and rules.
- Only replace platform parts if needed (file save, print, storage differences).

## Keep it DRY and simple
- One place for money rules (Rial, integer).
- One place for Jalali date rules.
- One place for invoice number rules.
- One place for invoice total calculation.
- Reuse shared components (buttons, form fields, modal, table).
- Do not add generic layers "just in case".
