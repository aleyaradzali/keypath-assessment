# Keypath Education - Software Engineer Assessment
**Submitted by:** Aleya Radzali
**Role Applied:** Software Engineer
**Date:** 11 May 2026

---

## Overview

This submission covers both parts of the assessment:

- **Part 1 — Design Exercise:** Architecture document for an Azure-based SMS message processing system
- **Part 2 — Frontend / Backend Exercise:** A working Employee Directory web application built on Microsoft Azure

---

## Part 1 — Design Exercise - SMS Message Processing System Design

See: `Assessment Part 1 - Design Exercise - Aleya Radzali.docx`

### Solution Summary
The design uses an event-driven, queue-based architecture on Microsoft Azure to process SMS messages from a `[Messages]` database table via a third-party API, targeting delivery within 10 minutes of creation.


## Part 2 — Frontend / Backend Exercise - Employee Directory Web Application

### Live Demo
- **API (Swagger):** `https://employeedirectory-api-chhmbjbacfb2a9dn.southeastasia-01.azurewebsites.net/swagger`
- **Frontend:** Open `EmployeeDirectory.Frontend/index.html` in a browser

### Tech Stack
| Layer | Technology |
|---|---|
| Backend API | C# / ASP.NET Core 9 / Entity Framework Core |
| Database | Azure SQL Database |
| Frontend | HTML5 / CSS3 / JavaScript |
| Hosting | Azure App Service (Free F1) |
| ORM | Entity Framework Core 9 |

### Project Structure
```
EmployeeDirectory/
├── EmployeeDirectory.API/
│   ├── Controllers/
│   │   └── EmployeesController.cs   ← API endpoints
│   ├── Data/
│   │   └── AppDbContext.cs          ← EF Core context + seed data
│   ├── Models/
│   │   └── Employee.cs              ← Employee model
│   ├── Migrations/                  ← EF Core migrations
│   ├── Program.cs                   ← App setup, CORS, DI
│   ├── appsettings.json             ← Connection string config
│   └── EmployeeDirectory.API.csproj
└── EmployeeDirectory.Frontend/
    ├── index.html                   ← Main HTML shell
    ├── css/
    │   └── styles.css               ← All styling
    └── js/
        ├── config.js                ← API URL & constants
        ├── api.js                   ← All API calls
        ├── table.js                 ← Table rendering & sorting
        ├── pagination.js            ← Pagination logic
        ├── search.js                ← Search with debounce
        ├── form.js                  ← Add employee form
        └── app.js                   ← Main controller & state
```

### API Endpoints
| Method | Endpoint | Description | Format |
|---|---|---|---|
| GET | `/api/employees` | Get employees with search, sort, pagination | Query string |
| POST | `/api/employees/json` | Add employee | JSON body |
| POST | `/api/employees/form` | Add employee | multipart/form-data |
| POST | `/api/employees/query` | Add employee | Query string |
| DELETE | `/api/employees/{id}` | Delete employee | — |

### Frontend Features
- ✅ Search with minimum 3 characters and 400ms debounce
- ✅ Sortable columns (ascending / descending toggle)
- ✅ Pagination with configurable page size (5 / 10 / 20)
- ✅ Add employee via 3 different submission formats
- ✅ Delete employee with confirmation
- ✅ Responsive design
- ✅ Stats bar (total, filtered results, current page)

---

## How to Run Locally (Dev)

### Prerequisites
- .NET 9 SDK
- SQL Server or Azure SQL Database
- VS Code with C# Dev Kit extension

### Steps

**1. Clone / unzip the project**

**2. Update connection string in `appsettings.json`:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Your SQL connection string here"
  }
}
```

**3. Run database migrations:**
```bash
cd EmployeeDirectory.API
dotnet ef database update
```

**4. Run the API:**
```bash
dotnet run
```
API runs at: `http://localhost:5001`
Swagger UI: `http://localhost:5001/swagger`

**5. Update `js/config.js` with your API URL:**
```javascript
API_BASE: 'http://localhost:5001/api/employees'
```

**6. Open `EmployeeDirectory.Frontend/index.html` in a browser**

---

## Sample Data

The application is pre-seeded with **15 sample employees** across departments:
Engineering, Product, Design, HR, Marketing, and Finance.

---