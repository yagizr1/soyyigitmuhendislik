using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using GioWeb.Data;
using GioWeb.Models;

namespace GioWeb.Services;

public class AuthService
{
    private readonly IDbContextFactory<GioWebDbContext> _dbFactory;

    public AuthService(IDbContextFactory<GioWebDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<AppUser?> LoginAsync(string username, string password)
    {
        using var db = await _dbFactory.CreateDbContextAsync();
        var hash = HashPassword(password);
        return await db.AppUsers
            .FirstOrDefaultAsync(u => u.Username == username && u.PasswordHash == hash && u.IsActive);
    }

    public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        using var db = await _dbFactory.CreateDbContextAsync();
        var user = await db.AppUsers.FindAsync(userId);
        if (user == null) return false;

        if (user.PasswordHash != HashPassword(currentPassword)) return false;

        user.PasswordHash = HashPassword(newPassword);
        await db.SaveChangesAsync();
        return true;
    }

    public static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
