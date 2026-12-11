# Farm IQ

Farm IQ is a web-based home-gardening information and assistance system developed as a university group project at the University of Computer Studies (Pathein). It combines gardening resources with plant and disease information, cultivation guidance, an AI recommendation feature, and administrative content management.

> **Project:** Farm IQ  
> **Course shown in presentation:** CST-3257 – Applied Database and Application (C#, ADO.NET, ASP.NET)  
> **Institution:** University of Computer Studies (Pathein)  
> **Supervisor:** Daw Aye Aye Thein  
> **Group:** Group III

## Project Overview

The project is designed to help users with home gardening. The presentation describes a knowledge base containing tutorials, videos, and books, together with an AI system that recommends crops and farming methods based on user-specific needs. It also describes two main roles: User and Admin.

## Features identified in the supplied source code

### User-facing features
- User registration, login/session-based access, logout, and profile pages.
- Plant browsing, plant details, and plant filtering.
- Plant disease information and disease search.
- AI-assisted cultivation recommendations using the Google Gemini API.
- A manual cultivation-advice page that retrieves cultivation tips and related videos from the database.
- Video library and book list.
- Image/gallery browsing.
- FAQs and contact pages.
- User-to-admin chat with conversation history and real-time updates through ASP.NET SignalR.
- Forgot-password and reset-password pages.

### Admin features
- Admin dashboard.
- User management.
- Plant management.
- Disease management.
- Video management.
- Book management.
- Gallery management.
- Admin chat for responding to user conversations.
- Settings management.

Feature availability may depend on the database contents and configuration. The source code includes the corresponding pages and code-behind files; this documentation does not claim that every external integration is currently configured or operational.

## Technology Stack

| Technology | Use |
|---|---|
| C# | Server-side application logic |
| ASP.NET Web Forms | Web application framework (`.aspx` pages and code-behind) |
| .NET Framework 4.8 | Application target framework |
| ADO.NET (`System.Data.SqlClient`) | SQL Server database access |
| SQL Server LocalDB | Local database engine used by the connection string |
| SQL Server MDF | Database file stored in `App_Data` |
| HTML, CSS, JavaScript | Front-end structure, styling, and browser-side behavior |
| jQuery 3.7.1 | Browser-side JavaScript library |
| Bootstrap | UI styling and components |
| ASP.NET SignalR 2.4.3 | Real-time user/admin chat |
| Newtonsoft.Json 13.0.3 | JSON serialization/deserialization |
| Google Gemini API | AI cultivation recommendations |

## Project Structure

The main project is located in `FarmIQ/`:

```text
FarmIQ/
├── FarmIQ.sln
├── FarmIQ.csproj
├── Web.config
├── Global.asax
├── Startup.cs
├── App_Data/
│   ├── FarmIQ_DB.mdf
│   └── FarmIQ_DB_log.ldf
├── assets/
│   ├── css/
│   ├── js/
│   └── webfonts/
├── scripts/
├── *.aspx
├── *.aspx.cs
└── *.aspx.designer.cs
```

- `.aspx` files contain ASP.NET Web Forms pages.
- `.aspx.cs` files contain C# code-behind.
- `.aspx.designer.cs` files contain generated control declarations.
- `App_Data/FarmIQ_DB.mdf` is the included SQL Server database file.
- `Web.config` contains the database connection-string and Gemini API-key configuration entries.

## Requirements

Use a Windows development environment.

- Visual Studio 2022 with the **ASP.NET and web development** workload.
- .NET Framework 4.8 Developer Pack / targeting pack.
- SQL Server Express LocalDB (usually available through Visual Studio components).
- NuGet package restore.
- Internet access for the Gemini API and any externally hosted resources.

The project targets **.NET Framework 4.8**, not modern .NET / ASP.NET Core. VS Code alone is not the recommended environment for opening and running this Web Forms solution.

## Setup and Run

See [SETUP_GUIDE.md](SETUP_GUIDE.md) for detailed steps.

Quick outline:

1. Extract the project and open `FarmIQ/FarmIQ.sln` in Visual Studio 2022.
2. Allow NuGet packages to restore.
3. Confirm that the .NET Framework 4.8 targeting pack and SQL Server LocalDB are installed.
4. Confirm that `App_Data/FarmIQ_DB.mdf` exists.
5. Review the `FarmIQDB` connection string in `Web.config`. It uses `(LocalDB)\MSSQLLocalDB` and `|DataDirectory|/FarmIQ_DB.mdf`.
6. Configure a valid Gemini API key in the local development configuration if you want to use AI recommendations.
7. Set the web project as the startup project and run with IIS Express.

## Configuration and Secrets

**Important security warning:** The uploaded project archive contains a Gemini API key in configuration files, including `Web.config` and a build-output configuration copy. Treat that key as exposed.

Before publishing to GitHub:
1. Revoke or rotate the exposed key in the Google AI Studio / Google Cloud project that owns it.
2. Remove the old key from all tracked files and build-output copies.
3. Do not commit API keys, passwords, or other secrets. Keep real credentials only in a private local configuration or a secure secret store.
4. Review the repository history before making it public; removing a key from the latest file does not remove it from previous commits.

The database connection string uses Windows Integrated Security and a LocalDB attached MDF file. If you move the project to another machine, verify that LocalDB is installed and that the MDF file is present.

## Database

The supplied archive includes:
- `App_Data/FarmIQ_DB.mdf`
- `App_Data/FarmIQ_DB_log.ldf`

The presentation lists database objects including Users, Plants, PasswordResetTokens, Videos, Diseases, and ChatSessions. The application code also references other entities such as Regions, PlantTypes, AICache, ChatMessages, Settings, Books, and gallery-related records. The full schema should be checked in SQL Server before making database changes.

## AI Integration

The cultivation advisor code calls the Google Gemini `generateContent` API using the `gemini-2.5-flash` model. It also checks and saves responses in an `AICache` database table. A valid API key and internet access are required for this feature.

## Real-Time Chat

The application uses ASP.NET SignalR 2.4.3. The solution includes a SignalR hub (`ChatHub.cs`), a startup class that maps SignalR, and user/admin chat pages. Chat messages and sessions are stored in the SQL Server database.

## Team Members

The presentation lists these members:

- Ma Thet Htar Moe Myint (Leader)
- Ma Ei Sandar Pyae
- Ma Pyae Pyae Win
- Ma Thain Mawe Kabyar
- Mg Zin Thu Khant
- Mg Bhone Thant Nay
- Mg Nyan Lin Htet
- Mg Aung Min Khaing
- Ma Hnin Hsu Mon

## Academic Objectives

As stated in the presentation:
- Provide a user-friendly system for planning and managing home gardening.
- Offer educational content, including tutorials and videos about farming methods.
- Integrate AI recommendations for suitable crops and techniques based on user needs.
- Provide a single platform for gardening information, plant details, and disease management.
- Provide an administrative interface for managing and updating system content.

## Before Publishing to GitHub

The uploaded ZIP contains Visual Studio temporary files (`.vs`), build output (`bin`/`obj`), and package files. These are generally not needed in a source repository. Review and clean the repository before pushing.

A suitable `.gitignore` should exclude at least:
- `.vs/`
- `bin/`
- `obj/`
- user-specific Visual Studio files
- local secrets and private configuration
- generated logs and temporary files

Do not delete the only copy of the MDF database before making a backup. Decide whether the database file is appropriate to publish; if it contains personal or test data, replace it with a sanitized database backup.

## License

No license was included in the supplied materials. Add a license only after confirming that the team has the right to license the source code and redistribute included assets.
