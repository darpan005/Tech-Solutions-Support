# TechSolutionsSupport – Customer Support & Ticket Management System

A backend REST API built using **ASP.NET Core Web API and PostgreSQL** to manage customer support tickets. The system allows customers to create and track support tickets, agents to manage and resolve issues, and administrators to manage users and ticket assignments.

## 🚀 Tech Stack

- **Backend:** ASP.NET Core Web API (.NET 10)
- **Language:** C#
- **Database:** PostgreSQL
- **ORM:** Entity Framework Core
- **Authentication:** ASP.NET Core Identity
- **Authorization:** Role-Based Authorization
- **Authentication Tokens:** JWT (JSON Web Token)
- **API Testing:** Postman
- **Version Control:** Git & GitHub

## ✨ Features Implemented

### 1. Authentication & Authorization
- User registration and login.
- JWT-based authentication.
- Role-based authorization.
- Three user roles: Customer, Agent, and Admin.
- Password management through ASP.NET Core Identity.
- Active/Inactive user management.

### 2. Customer Features
- Register and log in.
- Create support tickets.
- View personal tickets.
- View individual ticket details.
- Update and delete eligible tickets.
- Send messages and communicate with support agents.
- Upload and view ticket attachments.
- View ticket activity history.
- Reopen resolved tickets with a reason.
- Close resolved tickets with optional feedback.
- Search tickets by title.
- Filter tickets by status and priority.
- Sort tickets by date and priority.
- Paginate ticket results.

### 3. Agent Features
- View assigned tickets.
- View individual assigned ticket details.
- Update ticket status.
- Resolve tickets with a resolution message.
- Reply to customer messages.
- Add internal notes.
- Upload and view attachments.
- View ticket history.

### 4. Admin Features
- View all support tickets.
- View all customers.
- View all agents.
- View unassigned tickets.
- Assign tickets to agents.
- Reassign tickets between agents.
- Activate or deactivate customers and agents.
- Automatically assign tickets to the active agent with the lowest ticket workload.
- Search and filter tickets by title, status, priority, and assigned agent.

### 5. Ticket Management
- Ticket creation and tracking.
- Ticket priority management.
- Ticket status management.
- Soft deletion of tickets.
- Automatic ticket history tracking.
- Ticket assignment and reassignment.
- File attachment management.

## 👥 User Roles

| Role | Responsibilities |
|---|---|
| Customer | Create tickets, track issues, communicate with agents, and manage eligible tickets. |
| Agent | Handle assigned tickets, communicate with customers, add internal notes, and resolve issues. |
| Admin | Manage users, monitor tickets, and assign or reassign tickets. |

## 🔄 Ticket Workflow

The ticket management workflow follows this process:

1. Customer creates a support ticket.
2. Ticket is automatically assigned to an available agent when one is active.
3. Agent investigates the issue.
4. Agent communicates with the customer if additional information is required.
5. Agent resolves the ticket.
6. Customer can either close the ticket or reopen it if the issue is not fixed.

**Ticket Statuses:**
- Open
- In Progress
- Waiting For Customer
- Resolved
- Closed

## 🧠 Important Backend Concepts Used

This project helped me implement and understand several ASP.NET Core backend concepts:

- Dependency Injection (DI)
- Repository-style separation using Interfaces and Services
- DTOs (Data Transfer Objects)
- Async/Await programming
- Entity Framework Core and LINQ
- Database queries and filtering
- ASP.NET Core Identity
- JWT Authentication
- Role-Based Authorization
- Claims-based user identification
- File Upload Handling
- Soft Delete
- Pagination using Skip() and Take()
- Search using PostgreSQL ILike()
- Ticket Activity History
- Automatic workload-based ticket assignment

## 📁 Project Structure

```text
TechSolutionsSupport.API/
│
├── Controllers/
│   ├── TicketsController.cs
│   ├── AdminTicketsController.cs
│   ├── AdminAgentController.cs
│   └── AdminCustomersController.cs
│
├── Models/
│   ├── ApplicationUser.cs
│   ├── Ticket.cs
│   ├── TicketMessage.cs
│   ├── TicketNote.cs
│   ├── TicketAttachment.cs
│   └── TicketHistory.cs
│
├── DTOs/
│
├── Interfaces/
│   └── ITicketService.cs
│
├── Services/
│   └── TicketService.cs
│
├── Data/
│   └── AppDbContext.cs
│
├── Middleware/
│
├── Helpers/
│
├── Program.cs
└── appsettings.json
```

## ⚙️ Getting Started

### Prerequisites

Make sure you have installed:

- .NET 10 SDK
- PostgreSQL
- Visual Studio Code or Visual Studio
- Postman
- Git

### 1. Clone the Repository

```bash
git clone https://github.com/YOUR_USERNAME/TechSolutionsSupport.git
```

### 2. Navigate to the Project

```bash
cd TechSolutionsSupport/TechSolutionsSupport.API
```

### 3. Configure Database Connection

Configure your PostgreSQL connection string using .NET User Secrets or another secure configuration provider.

Example connection string:

```text
Host=localhost;Port=5432;Database=TechSolutionsSupportDB;Username=YOUR_USERNAME;Password=YOUR_PASSWORD
```

Configure the required JWT settings and initial Admin credentials using User Secrets.

**Important:** Never commit database passwords, JWT secret keys, or other credentials to GitHub.

### 4. Apply Database Migrations

```bash
dotnet ef database update
```

### 5. Run the Application

```bash
dotnet run
```

The API will start at the local URL displayed in your terminal.

## 🧪 API Testing

The backend APIs have been tested using Postman.

Some implemented endpoints:

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/tickets` | Create a ticket |
| GET | `/api/tickets/my-tickets` | Get customer's tickets |
| GET | `/api/tickets/{ticketId}` | Get ticket details |
| PUT | `/api/tickets/{ticketId}` | Update a ticket |
| DELETE | `/api/tickets/{ticketId}` | Delete a ticket |
| PATCH | `/api/tickets/{ticketId}/reopen` | Reopen a resolved ticket |
| PATCH | `/api/tickets/{ticketId}/close` | Close a resolved ticket |
| GET | `/api/tickets/search?search=login` | Search customer tickets |
| GET | `/api/tickets/my-tickets/filter?status=Open&priority=High` | Filter tickets |
| GET | `/api/tickets/my-tickets/sort?sortBy=Date&sortOrder=Descending` | Sort tickets |
| GET | `/api/tickets/my-tickets/paginated?page=1&pageSize=10` | Paginate tickets |
| GET | `/api/admin/tickets` | Admin: View and filter all tickets |
| GET | `/api/admin/tickets/unassigned` | Admin: View unassigned tickets |
| GET | `/api/admin/customers` | Admin: View all customers |
| GET | `/api/admin/agents` | Admin: View all agents |

Protected endpoints require a valid JWT Bearer Token and the appropriate user role.

## 🛠️ Project Status

**Backend Development – In Progress**

Completed:
- Authentication and authorization.
- Customer ticket management.
- Agent ticket management.
- Admin management.
- Ticket assignment and reassignment.
- Messaging and attachments.
- Ticket history.
- Search, filtering, sorting, and pagination.
- Reopen and close ticket functionality.

Planned:
- Notification system.
- Dashboard and reports.
- Additional security and performance improvements.
- React frontend integration.
- Deployment.

## 🎯 Project Goal

The goal of this project is to build a practical, real-world customer support system while improving my skills in C#, ASP.NET Core Web API, Entity Framework Core, PostgreSQL, authentication, authorization, and backend development.

---

**Developed as a Full Stack Development Learning Project.**
