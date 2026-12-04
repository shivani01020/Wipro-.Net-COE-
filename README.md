# Event Management System

## About the Project

The Event Management System is a web-based application developed to make organizing and managing events easier. It provides a single platform where event organizers can create and manage events, while participants can explore events and register for them.

The main idea behind this project is to reduce the manual work involved in event management, such as maintaining registration records, checking seat availability, handling cancellations, and preparing reports.

The application has three types of users: Super Admin, Event Organiser, and Participant. Each user gets access to features based on their assigned role.

## Technologies Used

**Backend**
- ASP.NET Core Web API
- C#
- Entity Framework Core
- SQL Server

**Frontend**
- React
- HTML, CSS, and JavaScript
- Vite
- Axios

**Other Tools**
- JWT Authentication
- xUnit for unit testing
- Git and GitHub
- GitHub Actions
- Visual Studio Code

## What Can the Application Do?

### User Management
- Users can register and log in to the application.
- Passwords are stored securely using password hashing.
- JWT authentication is used to manage user sessions.
- Access to different features is controlled through user roles.
- Users can view and update their profile.
- Super Admins can manage users and their roles.

### Event Management
- Event Organisers can create and update events.
- Events can be published or cancelled.
- Events can be organized by category.
- Organisers can set event dates, locations, and participant limits.
- Event status is tracked by the application.

### Booking Management
- Participants can browse available events and register.
- Participants can cancel their bookings.
- The application checks event capacity before confirming a booking.
- When all seats are filled, additional registrations are placed on a waitlist.
- If a confirmed booking is cancelled, the next participant on the waitlist can be promoted automatically.
- Participants can view their booking history.

### Notifications
The application generates notifications for important booking activities, including confirmations, waitlisting, cancellations, and waitlist promotions. It also includes support for upcoming event reminders.

### Dashboard and Reports
The dashboard provides an overview of users, events, and bookings. Super Admins can also view event-wise reports containing confirmed bookings, waitlisted participants, cancellations, attendance, and available seats.

## User Roles

| User Role | What they can do |
|---|---|
| Super Admin | Manage users, assign roles, and view reports |
| Event Organiser | Create events, manage events, and handle bookings |
| Participant | Explore events, register, cancel bookings, and view booking history |

## Project Structure

The backend is organized using Clean Architecture to keep different parts of the application separate and easier to maintain.

```text
EventManagementSystem/
│
├── src/
│   ├── EventManagement.API/
│   ├── EventManagement.Application/
│   ├── EventManagement.Domain/
│   └── EventManagement.Infrastructure/
│
├── tests/
│   └── EventManagement.UnitTests/
│
├── frontend/
│
├── .github/
│   └── workflows/
│       └── dotnet-ci.yml
│
├── EventManagementSystem.slnx
└── README.md
```

## How to Run the Project

### Requirements

Before running the application, make sure you have:

- .NET SDK 11
- Node.js and npm
- SQL Server Express or SQL Server
- Git
- Visual Studio Code or Visual Studio

### Step 1: Clone the Repository

```bash
git clone https://github.com/shivani01020/Wipro-.Net-COE-.git
cd Wipro-.Net-COE-
```

### Step 2: Configure the Database

Create an `appsettings.Development.json` file inside `src/EventManagement.API/` and add your local database connection string and development JWT settings.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=EventManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "ReplaceWithYourDevelopmentSecretKey",
    "Issuer": "EventManagement.API",
    "Audience": "EventManagement.Client"
  }
}
```

Use your own development secret. Do not upload real credentials or secret keys to GitHub.

### Step 3: Update the Database

Run this command from the solution's root folder:

```bash
dotnet ef database update --project src/EventManagement.Infrastructure --startup-project src/EventManagement.API
```

### Step 4: Start the Backend

```bash
dotnet run --project src/EventManagement.API
```

The API will be available at:

`http://localhost:5038`

You can also check the API health using:

`http://localhost:5038/health`

### Step 5: Start the Frontend

Open another terminal and run:

```bash
cd frontend
npm install
npm run dev
```

Open the application in your browser:

`http://localhost:5173`

## Testing

Unit tests have been written using xUnit to check important parts of the application.

To run the tests:

```bash
dotnet test EventManagementSystem.slnx
```

**Latest test result: 9 tests passed.**

## GitHub Actions

GitHub Actions is used to automate the basic build and testing process.

Whenever code is pushed to the `main` branch or a pull request is created, the workflow:

- Restores the project dependencies.
- Builds the .NET solution.
- Runs the unit tests.

The CI workflow has been executed successfully on GitHub.

## Deployment Status

The application has been developed and tested locally. Azure deployment was planned as part of the capstone, but a live deployment has not been completed yet because of account verification limitations.

The project is structured so that it can be deployed to Azure App Service with a suitable database configuration.

## Future Improvements

Some improvements that can be considered in the future include:

- Email notifications for event updates.
- Email verification for password reset.
- Live deployment using Microsoft Azure.
- Additional reporting and analytics features.

## Developed By

**Shivani Dubey**

B.Tech – Computer Science and Engineering

GitHub: [shivani01020](https://github.com/shivani01020)

LinkedIn: [Shivani Dubey](https://linkedin.com/in/shivani-dubey-16a933293)

