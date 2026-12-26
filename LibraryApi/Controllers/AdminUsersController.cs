using System.ComponentModel.DataAnnotations;
using System.Text;
using LibraryApi.Data;
using LibraryApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/admin/users")]
[Authorize(Roles = "Admin")]
public class AdminUsersController(AppDbContext context) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateAdmin(CreateAdminDto dto)
    {
        if (Encoding.UTF8.GetByteCount(dto.Password) > 72)
            return BadRequest(new { message = "Password must be at most 72 UTF-8 bytes." });

        var email = dto.Email.Trim().ToLowerInvariant();
        if (await context.Users.AnyAsync(x => x.Email.ToLower() == email))
            return Conflict(new { message = "Email already exists." });

        var user = new User
        {
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = "Admin"
        };
        context.Users.Add(user);
        await context.SaveChangesAsync();
        return StatusCode(StatusCodes.Status201Created, new { user.Id, user.Email, user.Role });
    }
}

public class CreateAdminDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string Password { get; set; } = string.Empty;
}
