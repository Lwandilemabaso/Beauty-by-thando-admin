# Beauty by Thando – Admin Appointment Management System

## 1. Project Overview

Beauty by Thando Admin is an appointment management application developed using ASP.NET Core MVC and C#.

The application was created to help the salon owner manage client appointments submitted through the Beauty by Thando booking website.

The system receives booking requests through a REST API and stores appointment information in a SQL Server database.

The salon owner can view appointments, manage booking statuses, update appointment details, and record deposit payments.

The application works alongside the Beauty by Thando client booking website as part of a simple two-application solution.

## 2. Business Problem

Managing client appointments manually can be difficult, especially when booking requests are received through different communication channels.

The salon needed a simple way to organise incoming bookings and keep track of appointment information.

This application addresses that problem by providing a centralised system where the salon owner can:

- View all client appointments in one place.
- Track pending, confirmed and cancelled appointments.
- Update appointment information.
- Record whether a client has paid the required deposit.
- Automatically cancel pending appointments when the 48-hour deposit deadline expires and the deposit remains unpaid.

## 3. Key Features

- Appointment dashboard.
- View client appointment details.
- Receive booking requests through a REST API.
- Store appointment records in a SQL Server database.
- Create and edit appointments.
- Confirm or cancel appointments.
- Track deposit payment status.
- Automatically assign a pending status to new bookings.
- Set a 48-hour deposit payment deadline.
- Automatically cancel expired pending appointments when the dashboard or appointments page is opened.
- Display appointment statistics, including total, pending, confirmed and cancelled appointments.

## 4. Technologies Used

- C#
- ASP.NET Core MVC
- .NET 10
- Entity Framework Core
- SQL Server
- HTML5
- CSS3
- JavaScript
- Bootstrap
- REST API
- JSON

## 5. Database and API Integration

The application uses SQL Server to store appointment information.

Entity Framework Core  communicates with the database and performs database operations.

The application also exposes a REST API endpoint that receives booking requests from the Beauty by Thando client website.

When a client submits a booking:

1. The client website sends booking information to the admin application's API.
2. The API receives the booking data in JSON format.
3. The application creates a new appointment record.
4. The appointment is saved to the SQL Server database.
5. The new appointment appears in the administration dashboard with a Pending status.
This integration demonstrates communication between two separate ASP.NET Core applications.

## 6. Appointment Management Workflow

1. A client submits a booking through the Beauty by Thando website.
2. The booking is sent to the admin application through the REST API.
3. The appointment is stored in the database with a Pending status.
4. The salon owner opens the admin dashboard to view the booking.
5. The client pays the required 50% deposit and sends proof of payment through WhatsApp or email.
6. The salon owner manually verifies the payment and updates the deposit status.
7. Once the deposit is verified, the salon owner confirms the appointment.
8. If the deposit remains unpaid after 48 hours, the system automatically cancels the pending appointment when the dashboard or appointments page is opened.
The system supports manual deposit verification rather than automated payment processing.

## 7. Project Structure

- `Controllers/` – Handles application requests, appointment management and API operations.
- `Models/` – Contains appointment and database models.
- `Properties/` – Contains project launch and configuration settings.
- `Views/` – Contains the administration dashboard and appointment management pages.
- `wwwroot/` – Contains static files such as CSS, JavaScript and images.
- `Program.cs` – Configures application services, database connections and middleware.
- `appsettings.json` – Contains database connection strings and application configuration.
- `BeautyByThandoAdmin.csproj` – Defines the project and its dependencies.

## 8. Learning Outcomes

Through this project, I gained practical experience in:

- Developing an ASP.NET Core MVC application.
- Building CRUD (Create, Read, Update and Delete) functionality.
- Working with C# and Entity Framework Core.
- Connecting an application to a SQL Server database.
- Creating and applying database migrations.
- Building REST API endpoints.
- Receiving and processing JSON data.
- Integrating two separate web applications.
- Managing appointment statuses and business rules.
- Applying software development concepts to solve a real business problem.

## 9. Project Status

**Completed and tested.**

The administration application was successfully connected to the Beauty by Thando client booking website.

Booking submissions, database storage, appointment management, deposit tracking and appointment status updates tested successfully.

## 10. Future Improvements

Possible future enhancements include:

- Automated email notifications.
- Improved appointment calendar functionality.
- Additional appointment reporting features.

## 11. Conclusion

Beauty by Thando Admin demonstrates how a simple digital application can improve appointment management for a small business.

The project combines ASP.NET Core MVC, SQL Server, Entity Framework Core and REST API integration to create a practical appointment management solution.

---

**Developer:** Lwandile Mabaso
Personal Software Engineering Portfolio Project

**Project:** Beauty by Thando – Admin Appointment Management System
