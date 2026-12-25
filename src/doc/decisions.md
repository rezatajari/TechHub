# TechHub - Decisions

## Confirmed decisions

1. **Project name**: `TechHub` (no "Invoice" postfix in project name).
2. **Desktop host**: Blazor Hybrid with **WPF** (Windows first).
   - .NET 10 (`net10.0-windows10.0.17763.0`), `Microsoft.NET.Sdk.Razor`
   - Packages: `Microsoft.AspNetCore.Components.WebView.Wpf` 10.0.20, `Microsoft.AspNetCore.Components.Web` 10.0.16
3. **Future web**: possible later (Blazor WASM), so UI must stay reusable.
4. **Simple structure**: only 3 projects now (`Desktop`, `UI`, `Data`).
5. **No Domain project**: app is small (~10 pages).
6. **No repository interfaces now**: YAGNI. Add only when a real need appears.
7. **Database**: SQLite + EF Core 10.0.16.
   - File: `%LOCALAPPDATA%\TechHub\techhub.db` (one local file, easy backup, 100% offline)
   - Migrations in `TechHub.Data/Data/Migrations`
   - `AppDbContextFactory` lets `dotnet ef` work without starting WPF
8. **Build style**: vertical slice by feature (DB -> Logic -> UI -> Test).
9. **Code style**: clean, readable, DRY, YAGNI.
10. **UI framework**: **Bootstrap 5.3.9 (RTL build)**, stored locally in `TechHub.UI/wwwroot/lib/bootstrap/`.
    - Why: built-in RTL (`bootstrap.rtl.min.css` + `dir="rtl"`), ready forms/tables/cards, offline, no Node/npm build step.
    - Tailwind was considered and not used: needs a Node build step to scan `.razor` files and gives longer class lists in markup.
    - Only app theme + sidebar sizes stay in `TechHub.UI/wwwroot/css/techhub.css` (~35 lines).
11. **Tests**: no written scenario tests. Verify by build + running the app.
12. **Folder structure**: **business / feature folders**, not technical layer folders.
    - `TechHub.Data/Features/<Feature>/` = entity + service (CRUD + validation)
    - `TechHub.UI/Features/<Feature>/` = Razor page
    - `TechHub.Data/Infrastructure/` = shared DB plumbing only (DbContext, migrations, paths)
    - `TechHub.Desktop/` = thin WPF shell (WebView2 + DI only, no business code)
    - Why: ~10 CRUD features, easy to find all code of one feature, matches vertical slices, same structure works for future Blazor WASM.

## Product/spec decisions

- Main source: `TechHub_Invoice_Master_Brief_FA.md`.
- Currency: **Rial (IRR)**, integer only (no float for money).
- Date: Jalali for UI, stored in a sortable format too.
- Invoice must be snapshot-based (old invoice does not change when customer/service/settings change).
- Backup/Restore must be safe (validate before replace).

## Open points (to confirm later, before coding that feature)
- Tax/VAT: include now or later? (default: later, keep simple)
- Invoice status flow: only payment status now, or also draft/issued/cancelled?
- PDF export method: Windows print dialog first (simple) is recommended.
