using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using LibraryApi.Data;
using LibraryApi.Services;

var builder = WebApplication.CreateBuilder(args);
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true)
        .AddEnvironmentVariables().AddCommandLine(args);
}
var usePostgres = string.Equals(builder.Configuration["DatabaseProvider"], "Postgres",
    StringComparison.OrdinalIgnoreCase);

builder.Services.AddControllers();
if (usePostgres)
{
    var connection = builder.Configuration.GetConnectionString("PostgresConnection")
        ?? throw new InvalidOperationException("PostgresConnection is required.");
    if (connection.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase) ||
        connection.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase))
    {
        var uri = new Uri(connection);
        var credentials = uri.UserInfo.Split(':', 2);
        if (credentials.Length != 2) throw new InvalidOperationException("Invalid PostgreSQL URI.");
        connection = new Npgsql.NpgsqlConnectionStringBuilder
        {
            Host = uri.Host.Replace("-pooler.", ".", StringComparison.OrdinalIgnoreCase),
            Port = uri.IsDefaultPort ? 5432 : uri.Port,
            Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
            Username = Uri.UnescapeDataString(credentials[0]),
            Password = Uri.UnescapeDataString(credentials[1]),
            SslMode = Npgsql.SslMode.VerifyFull
        }.ConnectionString;
    }
    builder.Services.AddDbContext<PostgresAppDbContext>(options => options.UseNpgsql(connection));
    builder.Services.AddScoped<AppDbContext>(services => services.GetRequiredService<PostgresAppDbContext>());
}
else
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
}

builder.Services.AddScoped<IAuthService, AuthService>();
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key is required.");
if (!builder.Environment.IsDevelopment() && jwtKey.Length < 32)
    throw new InvalidOperationException("Use a unique JWT signing key of at least 32 characters.");
var key = Encoding.UTF8.GetBytes(jwtKey);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();
if (usePostgres && app.Configuration.GetValue<bool>("DatabaseMigrate"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PostgresAppDbContext>();
    await db.Database.MigrateAsync();
    var adminEmail = app.Configuration["BootstrapAdmin:Email"];
    var adminPassword = app.Configuration["BootstrapAdmin:Password"];
    if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
    {
        if (adminPassword.Length < 12)
            throw new InvalidOperationException("Bootstrap admin password must be at least 12 characters.");
        var existing = await db.Users.FirstOrDefaultAsync(x => x.Email == adminEmail.Trim());
        if (existing == null)
        {
            db.Users.Add(new LibraryApi.Models.User { Email = adminEmail.Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(adminPassword), Role = "Admin" });
            await db.SaveChangesAsync();
        }
        else if (existing.Role != "Admin")
            throw new InvalidOperationException("Bootstrap email belongs to an existing non-admin account.");
    }
}

if (!usePostgres) app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapControllers();
app.Run();
