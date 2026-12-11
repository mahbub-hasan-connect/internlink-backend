# InternLink — Backend API

InternLink is a full-stack internship-matching platform that connects students with recruiters through student profiles, an application status tracker, and a skill-match score. This repository contains the backend REST API.

**Frontend repo:** [internlink-frontend](https://github.com/mahbub-hasan-connect/internlink-frontend)

## Features

- JWT-based authentication with role-based authorization (Student / Recruiter / Admin)
- Student profile management (skills, resume data, tech stack)
- Job posting creation and management for recruiters, with ownership checks
- Application workflow with status tracking (Applied → Shortlisted → Interview → Offered / Hired / Rejected)
- Skill-match score: percentage of a job posting's required skills found in the student's listed skills
- In-app notifications on application status changes and recruiter messages (stored in the database, loaded when the page is opened)
- Admin endpoints to list users and suspend/reactivate accounts (suspended users cannot log in)
- CSV export of applicants for a job posting

## Tech Stack

- **Framework:** ASP.NET Core Web API (.NET)
- **ORM / Database:** Entity Framework Core (Code-First) with SQL Server
- **Auth:** JWT Bearer tokens, BCrypt password hashing
- **Architecture:** Layered — Controller → Service → Repository → DbContext

## Project Structure

```
Controllers/   → API endpoints
Services/      → business logic (interfaces + implementations)
Repositories/  → data access layer (interfaces + implementations)
Models/        → EF Core entities
DTOs/          → request/response data transfer objects
Data/          → AppDbContext
Migrations/    → EF Core migrations
```

## Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB works fine for development)

### Setup

1. Clone the repo:
   ```
   git clone https://github.com/mahbub-hasan-connect/internlink-backend.git
   cd internlink-backend
   ```
2. Copy the example config and fill in your own values:
   ```
   copy appsettings.json.example appsettings.json
   ```
   Then open `appsettings.json` and set your own `Jwt:Key` (any long random string) and adjust the `DefaultConnection` string if needed.
3. Apply database migrations:
   ```
   dotnet ef database update
   ```
4. Run the API:
   ```
   dotnet run --launch-profile https
   ```
   The API will be available at `https://localhost:7182`.

## Authentication & Authorization

Every protected endpoint requires a `Bearer` JWT token (obtained from `POST /api/AuthControllerAC1/login`). Role checks are enforced server-side via `[Authorize(Roles = "...")]`, so access control cannot be bypassed from the client.

Public registration only creates **Student** or **Recruiter** accounts. Admin accounts are not created through the API; create one directly in the database (set `Role` = 2 on an existing user).

## Skill-Match Scoring

The match score is a simple rule-based overlap, not machine learning: both skill lists are split on commas, trimmed and lower-cased, and the score is `matching required skills / total required skills × 100`. It also returns the matching and missing skills. See `Services/SkillMatchServiceSMS1.cs`.

Limitation: it only matches exact skill names, so `JS` and `JavaScript` count as different skills.

## Known limitations

- No automated tests, Docker setup, or CI yet.
- Not deployed; runs locally only.
- A suspended user's existing token stays valid until it expires (24 hours).

## Author

Built by **Mahbub Hasan** as part of a university Software Engineering project.
