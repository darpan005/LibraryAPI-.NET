# Folio Library deployment

## Render and Neon

1. Create a free project at Neon and open its Connect dialog. Use the direct connection (disable connection pooling) for startup migrations.
2. Convert the connection details to an Npgsql connection string, for example `Host=YOUR_HOST;Port=5432;Database=neondb;Username=YOUR_USER;Password=YOUR_PASSWORD;SSL Mode=Require`. Keep it secret. Quote values containing semicolons using Npgsql connection-string syntax.
3. Push the project to a Git repository. Never commit appsettings.Local.json, credentials, bin or obj. Existing tracked build artifacts should be removed from Git tracking before publishing.
4. In Render, create a Blueprint from that repository and select the free plan. The root render.yaml builds the Dockerfile and prompts for ConnectionStrings__PostgresConnection. Render generates Jwt__Key.
5. For the first deployment, add BootstrapAdmin__Email and BootstrapAdmin__Password as secret environment variables in Render. Use a unique password of at least 12 characters. The app creates the administrator only if the email does not exist. Remove the bootstrap variables after successful creation.
6. Open the Render URL and sign in. Check /health and test book creation and borrowing.

The application runs EF Core migrations on startup when DatabaseMigrate is true. For a production deployment, use a dedicated migration step and restricted runtime database permissions. Neon starts with a new database. Existing SQL Server records require a separate data migration.

Render free services spin down when idle. Neon also suspends compute after inactivity. Check both providers' current limits and billing settings.

## Local development

SQL Server remains the default. Copy the local connection string and JWT settings into appsettings.Local.json, which is ignored by Git and loaded only in Development. Alternatively use .NET user secrets or environment variables. Run `dotnet ef database update --context AppDbContext` and `dotnet run` from LibraryApi.

To use PostgreSQL locally, set DatabaseProvider=Postgres, ConnectionStrings__PostgresConnection and Jwt__Key. Run `dotnet ef database update --context PostgresAppDbContext`. Use a unique signing key of at least 32 characters outside development.

Public registration always creates members. Administrator bootstrapping is available for PostgreSQL when DatabaseMigrate is enabled.
