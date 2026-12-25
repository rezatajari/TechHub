# TechHub - Roadmap

## Project goal
Build a small, offline, personal invoice app for TechHub (Windows first).
The app helps create and manage invoices, customers, and services.

## Main rules
- Project name: `TechHub` (no extra postfix).
- Windows first (Blazor Hybrid + WPF).
- Keep code reusable for future Web version (Blazor WASM).
- Very simple design (small app, about 10 pages).
- No Domain project. No Repository interfaces now (YAGNI).
- Use vertical slices: for each feature do **DB -> Logic -> UI -> Test**.
- Keep code clean, readable, DRY, and small.

## Tech choice
- .NET 10
- Blazor Hybrid (WPF host + WebView2)
- Razor Class Library for UI (reusable)
- Bootstrap 5.3.9 RTL (local CSS file)
- SQLite + EF Core
- Local files only (offline)

## Source of truth
- Main spec: `../TechHub_Invoice_Master_Brief_FA.md`
- Old spec: `../TechHub-invoice.md` (reference only when no conflict)
- Note: `TechHub-Invoice-Setup-Guide.pdf` could not be read by this assistant.

## Phases

### Phase 0 - Foundation
Goal: app runs on Windows and basic structure is ready.
- Create solution and projects (`Desktop`, `UI`, `Data`)
- Run Blazor Hybrid in WPF
- Setup SQLite + EF Core
- Setup base layout (RTL, sidebar, top bar)
- Setup basic styles and theme tokens

### Phase 1 - Basic data (master data)
Goal: user can save main data.
- Settings
- Categories
- Services
- Customers

### Phase 2 - Invoice core
Goal: user can create invoice fast and safely.
- Date + money helpers (Jalali, Rial)
- Invoice number generator (unique, per day)
- Invoice create/edit page
- Draft autosave / restore
- Invoice list and search

### Phase 3 - Payments and dashboard
Goal: user can track payment and see real summary.
- Payments (paid / partial / unpaid)
- Dashboard cards and recent invoices
- Simple reports (only real data)

### Phase 4 - Print and backup
Goal: user can print and protect data.
- A5 preview and print/PDF
- Backup export (JSON)
- Restore import (safe validation)
- Final polish and manual tests

### Phase 5 - Future web (later)
Goal: run same UI with web host.
- Add `TechHub.Web` (Blazor WASM)
- Reuse `TechHub.UI` and most logic
- Add web-only storage/service only if needed

## Feature order (vertical slice)
1. F0 Foundation
2. F1 Settings
3. F2 Categories
4. F3 Services
5. F4 Customers
6. F5 Invoice create/edit + draft + snapshot
7. F6 Invoice list/history
8. F7 Payments/status
9. F8 Dashboard
10. F9 Print/PDF (A5)
11. F10 Backup/Restore
12. F11 Polish/tests

## Definition of done (for every feature)
- DB works (table/entity saved correctly)
- Logic works (rules and validation)
- UI works (user can use it)
- Basic test passed (manual)
- No fake button
- No broken old feature
