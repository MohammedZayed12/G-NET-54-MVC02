# Forge Fitness Club

Forge is a web application for managing a multi-branch fitness club. It brings day-to-day membership, training, and access workflows together in one place.

## Features

- Manage branches, membership plans, member profiles, and trainer profiles
- Schedule training sessions and manage member bookings
- Record attendance with signed QR codes
- Control staff access with roles and permission claims
- Member dashboard and notifications
- Email confirmation for new accounts

## Built with

| Area | Technology |
| --- | --- |
| Web app | ASP.NET Core MVC, Razor, .NET 10 |
| Data | Entity Framework Core, SQL Server |
| Accounts and access | ASP.NET Core Identity, role and permission policies |
| Live updates | SignalR |

## Solution layout

| Project | Purpose |
| --- | --- |
| `WebAppplication` | MVC web application, views, and HTTP endpoints |
| `GymManagment.Busniess` | Business logic, services, and domain models |
| `GymManagment.DataAccess` | EF Core context, repositories, and migrations |
| `GymManagment.UnitTests` | Unit test project |

## Run locally

### Requirements

- .NET 10 SDK
- SQL Server (LocalDB, Express, or a development instance)
- SMTP credentials for account confirmation emails

### Configure secrets

From the repository root, initialize User Secrets for the web project:

```powershell
dotnet user-secrets init --project WebAppplication/GymManagmentPresentation.csproj
```

Set a SQL Server connection string and the QR signing key. Keep real credentials in User Secrets or environment variables; do not commit them.

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=ForgeGym;Trusted_Connection=True;TrustServerCertificate=True" --project WebAppplication/GymManagmentPresentation.csproj
dotnet user-secrets set "Qr:SigningKey" "replace-with-a-random-secret-at-least-32-bytes-long" --project WebAppplication/GymManagmentPresentation.csproj
```

Configure email confirmation using your SMTP provider:

```powershell
dotnet user-secrets set "Email:Smtp:Host" "smtp.example.com" --project WebAppplication/GymManagmentPresentation.csproj
dotnet user-secrets set "Email:Smtp:Port" "587" --project WebAppplication/GymManagmentPresentation.csproj
dotnet user-secrets set "Email:Smtp:EnableSsl" "true" --project WebAppplication/GymManagmentPresentation.csproj
dotnet user-secrets set "Email:Smtp:From" "gym@example.com" --project WebAppplication/GymManagmentPresentation.csproj
dotnet user-secrets set "Email:Smtp:Username" "your-smtp-username" --project WebAppplication/GymManagmentPresentation.csproj
dotnet user-secrets set "Email:Smtp:Password" "your-smtp-password" --project WebAppplication/GymManagmentPresentation.csproj
```

To create the initial administrator, configure both bootstrap values with a new email and a strong password:

```powershell
dotnet user-secrets set "AdminBootstrap:Email" "admin@example.com" --project WebAppplication/GymManagmentPresentation.csproj
dotnet user-secrets set "AdminBootstrap:Password" "use-a-unique-strong-password" --project WebAppplication/GymManagmentPresentation.csproj
```

### Apply migrations and start

Install the EF Core command-line tool if needed, then apply the checked-in migrations and run the web app:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.12
dotnet ef database update --project GymManagment.DataAccess/GymManagment.DataAccess.csproj --startup-project WebAppplication/GymManagmentPresentation.csproj
dotnet run --project WebAppplication/GymManagmentPresentation.csproj
```

Open the local HTTPS address printed by `dotnet run`.

## Security notes

- Do not commit SMTP passwords, database credentials, administrator passwords, or QR signing keys.
- Use a unique, randomly generated QR signing key with at least 32 bytes of secret material.
- Configure HTTPS and production-specific secrets before deploying.

## License

No license has been declared for this repository yet.
