# Farm IQ — Academic Project Description

## Project Information

- **Project title:** Farm IQ
- **Institution:** University of Computer Studies (Pathein)
- **Course:** CST-3257 – Applied Database and Application (C#, ADO.NET, ASP.NET)
- **Supervisor:** Daw Aye Aye Thein
- **Project type:** Group project
- **Group:** Group III
- **Technology stack:** C#, ASP.NET Web Forms, .NET Framework 4.8, ADO.NET, SQL Server LocalDB, HTML, CSS, JavaScript, Google Gemini API, ASP.NET SignalR

## Project Description

Farm IQ is a web-based home-gardening assistance system designed to bring gardening knowledge and practical guidance together in one platform. It provides plant information, disease-related information, educational resources such as books and videos, and cultivation guidance. The project also includes an AI-assisted recommendation feature intended to suggest suitable crops and farming methods based on user-specific information.

The application separates general user functions from administrative functions. Users can browse gardening resources, manage their profiles, use cultivation and disease information features, and communicate with an administrator. Administrators can manage users and the platform's gardening content through dedicated management pages.

## Main Features

### User
- Account registration, login, profile, and password reset pages.
- Plant list, plant details, and plant browsing.
- Plant disease information and search.
- AI-powered cultivation recommendations using Google Gemini.
- Manual cultivation tips.
- Video library and book list.
- Gallery, FAQs, and contact pages.
- Real-time chat with an administrator using SignalR.

### Admin
- Dashboard.
- User management.
- Plant and disease management.
- Video and book management.
- Gallery management.
- Admin-user chat.
- System settings.

## Technologies Used

- **C#:** Server-side programming.
- **ASP.NET Web Forms:** Multi-page web application framework.
- **ADO.NET:** Database connectivity and data operations.
- **SQL Server LocalDB:** Relational database storage.
- **HTML, CSS, JavaScript:** Front-end development.
- **Google Gemini API:** AI-assisted cultivation recommendations.
- **ASP.NET SignalR:** Real-time chat communication.

## CV-Friendly Version

**Farm IQ — Home Gardening Assistance System | Group Project**  
*C#, ASP.NET Web Forms, ADO.NET, SQL Server, JavaScript, Google Gemini API, SignalR*

Contributed to the development of a web-based home-gardening platform that brings together plant information, disease guidance, educational resources, and cultivation advice. The system includes AI-assisted crop and cultivation recommendations, user account features, real-time user-admin chat, and an administrative interface for managing gardening content.

**Important:** The uploaded presentation and source code identify you as the group leader, but they do not specify your individual coding responsibilities. Before using this in your CV, edit “Contributed to” to accurately describe the modules you personally designed, implemented, tested, or coordinated. Do not claim ownership of every feature unless that reflects your actual work.

## Implementation Notes

The source archive targets .NET Framework 4.8 and uses ASP.NET Web Forms with ADO.NET and SQL Server LocalDB. It includes a SQL Server MDF database under `App_Data`, a Gemini API integration in the cultivation advisor code, and SignalR-based chat components.

The AI feature requires a valid API key. The supplied archive contained a configured key; it should be revoked/rotated and removed before the project is published publicly.
