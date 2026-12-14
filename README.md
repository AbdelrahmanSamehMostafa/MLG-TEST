# MLG-TEST

ASP.NET Core (.NET 10) app for managing employees and departments, with a REST API and an integration with [reqres.in](https://reqres.in).

## Requirements

- .NET 10 SDK
- SQL Server Express (`localhost\SQLEXPRESS`)

To use another SQL Server, change `ConnectionStrings:DefaultConnection` in `MLG-TEST/appsettings.json`.

## Setup

Run these from the `MLG-TEST` project folder.

1. Store your reqres.in API key in user secrets. Do not put it in `appsettings.json`.

   ```bash
   dotnet user-secrets set "Reqres:ApiKey" "your-api-key"
   ```

2. Create the database. Install the EF Core tool first if you don't have it.

   ```bash
   dotnet tool install --global dotnet-ef
   dotnet ef database update
   ```

3. Start the app.

   ```bash
   dotnet run --launch-profile http
   ```

The app runs at http://localhost:5299. User secrets are loaded only in the Development environment, which the launch profile sets.

## REST API

| Method | URL | Description |
|---|---|---|
| GET | `/api/employees` | All employees |
| GET | `/api/employees/developer` | Employees named "developer" |
| POST | `/api/employees` | Add an employee |
| GET | `/api/users?page=2` | Users from reqres.in |

Example body for `POST /api/employees`:

```json
{
  "name": "developer",
  "email": "developer@example.com",
  "hireDate": "2026-12-14",
  "departmentId": 1
}
```

`hireDate` is optional. `departmentId` is `1` (IT) or `2` (HR).

## Pages

| URL | Description |
|---|---|
| `/Employees` | Employee list |
| `/Employees/Create` | Add an employee |
| `/Departments` | Departments |
| `/Users` | Users from reqres.in |
