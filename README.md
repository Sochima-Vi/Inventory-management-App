# IDT Inventory Management

A web app for managing users and their assigned inventory items, with PDF export support.

## Stack

- **Backend** — ASP.NET Core 9 Web API, EF Core InMemory, QuestPDF
- **Frontend** — React 18 + TypeScript, Vite, Material UI

## Getting started

### Backend

```bash
cd backend/InventoryManagement.Api
dotnet run
# API runs on http://localhost:5000
```

### Frontend

```bash
cd frontend
npm install
npm run dev
# UI runs on http://localhost:5173
```

The Vite dev server proxies `/api` to `localhost:5000`, so no CORS issues during development.

## Features

- **Users page** — list, add, and delete users
- **Inventory page** — list items with filters by type, comment, and assigned user
- **Soft delete** — deleted items are greyed out in the UI and excluded from exports
- **PDF export** — two distinct templates:
  - *Template 1* — full table layout (landscape A4), best for overviews
  - *Template 2* — grouped by user (portrait A4), best for per-person reports
- **Database seeder** — pre-loads 4 users and 10 items on first run

## Running tests

```bash
cd backend/InventoryManagement.Tests
dotnet test
```
