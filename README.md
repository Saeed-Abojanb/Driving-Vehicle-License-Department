# DVLD: Driving & Vehicle License Department

A Windows desktop system for managing driving license applications, tests, and licenses. Built with C#, Windows Forms, ADO.NET, and SQL Server using a 3-tier architecture.

This is a course project (Programming Advices roadmap, course 19).

## Features

**People, users, and drivers**

- Add, edit, search, and filter people, including a personal photo
- Manage system users, activate or deactivate accounts, and change passwords
- Login screen with a "Remember Me" option
- View drivers and their license history

**Applications and tests**

- Local driving license applications per license class
- Blocks a duplicate application from the same person in the same class
- Schedule and take vision, written, and street tests, including retakes
- Manage application types, test types, and their fees

**Licenses**

- Issue local and international licenses
- Renew licenses (when expired or within 30 days of expiry)
- Replace lost or damaged licenses
- Detain licenses with a fine, and release them

## Architecture

```text
DVLD (Windows Forms UI)
        |
DVLDBusinessLogicLayer (business rules)
        |
DVLDAccessLayer (ADO.NET)
        |
SQL Server
```

| Project | Responsibility |
|---|---|
| `DVLD` | Forms, user controls, input validation |
| `DVLDBusinessLogicLayer` | Entities and business workflows |
| `DVLDAccessLayer` | SQL queries and database access |

## Tech Stack

- C# and .NET Framework 4.8
- Windows Forms
- ADO.NET
- SQL Server

## Getting Started

### Requirements

- Windows
- Visual Studio with the .NET desktop development workload
- .NET Framework 4.8 Developer Pack
- SQL Server (Express or Developer) and SQL Server Management Studio

### Setup

1. Clone the repository:

   ```bash
   git clone <repository-url>
   ```

2. In SQL Server Management Studio, run `database/DVLD.sql` to create the database.

3. Check the connection string in `DVLD/App.config`:

   ```xml
   <connectionStrings>
     <add name="DVLD"
          connectionString="Server=.;Database=DVLD;Integrated Security=True;"
          providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```

   For SQL Server Express, use `Server=.\SQLEXPRESS`.

4. Open `DVLD/DVLD.sln`, set `DVLD` as the startup project, and press `F5`.

### Demo Login

| Username | Password |
|---|---|
| `<demo-user>` | `<demo-password>` |

## Screenshots

_To be added: login, main screen, applications, test scheduling, license details._

## Known Limitations

- Multi-step operations (renew, replace, detain) do not use database transactions yet
- Passwords are hashed with SHA-256 without a salt
- No automated tests

## Possible Improvements

- Wrap multi-step operations in transactions
- Use a salted password hashing algorithm such as PBKDF2
- Expose the business logic through an ASP.NET Core Web API
