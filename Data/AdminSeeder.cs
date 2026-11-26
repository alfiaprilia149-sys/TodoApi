using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TodoApi.Models;

namespace TodoApi.Data;

public class AdminSeeder
{
    private readonly TodoDbContext _context;
    private readonly IConfiguration _configuration;

    public AdminSeeder(
        TodoDbContext context,
        IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task SeedAsync()
    {
        var email = _configuration["Admin:Email"]
            ?? throw new InvalidOperationException(
                "Admin Email belum dikonfigurasi."
            );

        var password = _configuration["Admin:Password"]
            ?? throw new InvalidOperationException(
                "Admin Password belum dikonfigurasi."
            );

        var adminExists = await _context.Users
            .AnyAsync(u => u.Email == email);

        if (adminExists)
        {
            Console.WriteLine("Akun Admin sudah tersedia.");
            return;
        }

        var admin = new User
        {
            Name = "Administrator",
            Email = email,
            Role = "Admin",
            CreatedAt = DateTime.UtcNow
        };

        var passwordHasher = new PasswordHasher<User>();

        admin.PasswordHash = passwordHasher.HashPassword(
            admin,
            password
        );

        _context.Users.Add(admin);

        await _context.SaveChangesAsync();

        Console.WriteLine("Akun Admin berhasil dibuat.");
    }
}
