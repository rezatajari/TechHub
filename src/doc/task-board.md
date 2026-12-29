# TechHub - Task Board (Feature Based)

## Rules
- Build by feature (vertical slice).
- For each feature do: **DB -> Logic -> UI -> Test**.
- Keep it simple (YAGNI, DRY, clean code).
- No repository interfaces now.
- No Domain project now.
- No written scenario tests (verify by build + run).
- Business / feature folders (`Features/<Name>` in Data and UI).
- Windows first, but keep UI reusable for future web.

## Source of truth
- Main: `../../TechHub_Invoice_Master_Brief_FA.md`
- Reference only: `../../TechHub-invoice.md`

---

## F0 - Foundation (project setup)

### Goal
Run TechHub desktop app with Blazor Hybrid (WPF) and SQLite.

### Done (project setup only)
- [x] Create solution `TechHub.slnx`
- [x] Create `TechHub.Data`, `TechHub.UI`, `TechHub.Desktop`
- [x] Add project references
- [x] WPF Blazor Hybrid host (`Microsoft.AspNetCore.Components.WebView.Wpf` 10.0.20)
- [x] DI setup (`AddWpfBlazorWebView`)
- [x] `TechHub.UI/App.razor` root component (basic placeholder)
- [x] RTL `index.html` + shared CSS link
- [x] Build with 0 warnings / 0 errors
- [x] App opens on Windows (window title: `TechHub`)

### Done (SQLite + layout)
- [x] Add EF Core + SQLite packages (10.0.16) to `TechHub.Data`
- [x] Create `AppDbContext`, `AppSettings` (bootstrap), `TechHubPaths`, `AppDbContextFactory`
- [x] Add `InitialCreate` migration (`Infrastructure/Migrations`)
- [x] Add `DatabaseInitializer` (Migrate + seed settings on startup)
- [x] Add `SettingsService` (basic Get)
- [x] Register DbContext/services in `TechHub.Desktop` DI
- [x] Add `MainLayout.razor` (Sidebar + Header + `@Body`) with Bootstrap RTL classes
- [x] Use Bootstrap 5.3.9 RTL (local file, no CDN, no Node build)
- [x] Keep only small `css/techhub.css` for theme + shell sizes (no fake menu buttons yet)
- [x] Build: 0 warnings / 0 errors
- [x] Run app: `%LOCALAPPDATA%\TechHub\techhub.db` is created

### Next (when real pages arrive)
- [ ] Add menu items together with their real pages
- [ ] F1: full Settings fields + second migration

---

## F1 - Settings (done)

### Goal
Save and load TechHub settings.

### DB
- [x] Complete `Settings` fields (brand, owner, phone, address, payment info, invoice defaults)
- [x] Money stored as integer Rial (`DefaultDiscountRial`)
- [x] Migration `AddSettingsFields`

### Logic
- [x] `SettingsService.Get()` (defaults for first run)
- [x] `SettingsService.Save()` + validation (Persian error messages)

### UI
- [x] `SettingsPage` with Bootstrap cards and RTL form
  - [x] Provider/Brand info
  - [x] Payment info
  - [x] Invoice defaults
- [x] Save + Cancel (reload saved values) + success/error messages (Persian)
- [x] Real `تنظیمات` menu item in sidebar + Blazor routing (`/`, `/settings`)

---

## F2 - Categories (done)

### Goal
Manage service categories.

### DB
- [x] `Category` entity/table (Id, Name, IsActive, SortOrder, timestamps)
- [x] Unique index on Name
- [x] Migration `AddCategories`

### Logic
- [x] `CategoryService` (GetAll / Save / ToggleActive)
- [x] Validation (name required, no duplicate name, sort order >= 0, Persian errors)

### UI
- [x] `CategoriesPage` (`/categories`) with Bootstrap form + table
- [x] Add/edit category form + Cancel edit
- [x] Active/inactive toggle + status badge + empty state
- [x] Real `دسته‌بندی‌ها` menu item in sidebar

### Note for F3
- Inactive categories must not be used for new services by default.

---

## F3 - Services (service catalog) (done)

### Goal
Manage services and prices for invoice use.

### DB
- [x] `TechHub.Data/Features/Services/ServiceItem.cs` (Code, Name, CategoryId, DefaultDescription, DefaultPriceRial, Unit, IsActive, timestamps)
- [x] Unique index on Code, FK to Categories (`Restrict`)
- [x] Migration `AddServiceItems`

### Logic
- [x] `ServiceCatalogService` (GetAll with search + category filter, Save, ToggleActive)
- [x] Validation (unique code, required name, price integer >= 0, Persian errors)

### UI
- [x] `TechHub.UI/Features/Services/ServicesPage.razor` (`/services`) with Bootstrap form + table
- [x] Search + category filter + active/inactive badge
- [x] Real `سرویس‌ها` menu item in sidebar
- [x] Inactive categories are not offered for new services

### Note for F5
- Inactive services must not appear in the invoice picker by default.

---

## F4 - Customers (backend done)

### Goal
Manage customers and select them in invoices.

### DB
- [x] `Customer` entity/table (Name, Phone, Notes, IsArchived, timestamps)
- [x] Migration `AddCustomers`

### Logic
- [x] `CustomerService` (list/add/edit/archive/search)
- [x] Validation (name required, phone format basic check)

### UI
- [ ] `CustomersPage` list + form
- [ ] Search
- [ ] Archive/delete confirm

### Test
- [ ] Customer CRUD works
- [ ] Search works
- [ ] Archived/deleted customer does not break old invoices (snapshot in F5)

---

## F5 - Invoice create/edit (core)

### Goal
Create and edit invoices fast and safe.

### DB
- [ ] `Invoice` entity/table (number, date, totals, status, notes, snapshots)
- [ ] `InvoiceItem` entity/table (service snapshot, qty, unit price, line total)
- [ ] `InvoiceNumberCounter` or safe numbering table
- [ ] `InvoiceDraft` table (single active draft)

### Logic
- [ ] `JalaliDateHelper` (format/parse/sort key)
- [ ] `MoneyHelper` (Rial format/parse integer)
- [ ] `InvoiceNumberService` (YYYYMMDD-XXX, unique per day)
- [ ] `InvoiceService` (create/update/calc totals/validation/snapshot)
- [ ] Draft save/load/clear

### UI
- [ ] `InvoiceEditorPage`
- [ ] Customer select + quick add customer
- [ ] Service picker + auto fill description/price
- [ ] Rows add/remove + qty +/- 
- [ ] Totals box (subtotal, discount, total, amount in words)
- [ ] Save / Preview / Print buttons (real actions)
- [ ] Draft autosave indicator

### Test
- [ ] Invoice number is unique
- [ ] Totals are correct (Rial)
- [ ] Draft recovers after reopen
- [ ] Saved invoice keeps snapshot (old data does not change later)

---

## F6 - Invoice list/history

### Goal
View and manage saved invoices.

### DB
- [ ] Add useful indexes (date, number, status)

### Logic
- [ ] `InvoiceService` query methods (search/filter/sort)
- [ ] Delete with confirm

### UI
- [ ] `InvoicesPage` table/list
- [ ] Search + date/status filters
- [ ] Actions: view/edit/print/delete

### Test
- [ ] List shows real data
- [ ] Search/filter works
- [ ] Open old invoice works

---

## F7 - Payments and status

### Goal
Track invoice payments simply.

### DB
- [ ] `Payment` entity/table (InvoiceId, AmountRial, Date, Method, Note)

### Logic
- [ ] `PaymentService` (add/delete/list)
- [ ] Payment status calc (unpaid/partial/paid)

### UI
- [ ] Payment section (invoice page or details page)
- [ ] Show paid amount and remaining

### Test
- [ ] Partial/full payment works
- [ ] Status updates correctly
- [ ] No negative/invalid amounts

---

## F8 - Dashboard

### Goal
Show real summary (no fake data).

### DB
- [ ] Queries for counts/sums/recent invoices

### Logic
- [ ] `DashboardService` (real stats only)

### UI
- [ ] `DashboardPage` stat cards
- [ ] Recent invoices
- [ ] Quick actions
- [ ] Empty state when no data

### Test
- [ ] Numbers match real records
- [ ] Empty state shows correctly

---

## F9 - Print / A5 / PDF

### Goal
Print invoice cleanly on A5.

### DB
- [ ] No new DB table (use snapshots)

### Logic
- [ ] Map invoice to print model (customer/internal mode)

### UI
- [ ] `InvoicePreviewPage` / print component
- [ ] Print CSS for A5 (RTL, margins, page break)
- [ ] Print button (Windows)

### Test
- [ ] A5 layout is correct
- [ ] No app menu/buttons in print
- [ ] Multi-page invoice works

---

## F10 - Backup / Restore

### Goal
Protect local data.

### DB
- [ ] Include all needed tables in backup model

### Logic
- [ ] `BackupService` export JSON
- [ ] `BackupService` import + validate + safe replace
- [ ] Version field in backup file

### UI
- [ ] `BackupPage` (Export / Import)
- [ ] Confirm dialogs and clear warnings

### Test
- [ ] Export creates valid file
- [ ] Invalid file does not damage data
- [ ] Restore works completely

---

## F11 - Polish and QA

### Goal
Make it stable for daily personal use.

### Logic
- [ ] Final validation messages (Persian, clear)
- [ ] Edge cases (empty rows, discount > total, duplicate number)

### UI
- [ ] Empty states
- [ ] Loading/saving states
- [ ] Better spacing and readability
- [ ] Mobile/tablet size check (basic)

### Test
- [ ] Manual test checklist for all features
- [ ] No fake buttons
- [ ] No crash on normal use
