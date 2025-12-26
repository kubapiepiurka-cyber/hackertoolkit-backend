using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();
app.UseCors();
app.UseStaticFiles();

// STAŁA LOKALIZACJA dla bazy danych (nie ginie po restarcie!)
string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
string dbFolder = Path.Combine(appDataPath, "HackerToolkit_AdminPanel");
Directory.CreateDirectory(dbFolder);
string DB = Path.Combine(dbFolder, "users.json");

Console.WriteLine($"📂 Database location: {DB}");

// Load users from file
List<User> Load()
{
    Console.WriteLine($"[LOAD] Attempting to load from: {Path.GetFullPath(DB)}");
    
    if (!File.Exists(DB))
    {
        Console.WriteLine("[LOAD] File doesn't exist, creating empty database");
        File.WriteAllText(DB, "[]");
        return new List<User>();
    }
    
    try
    {
        var json = File.ReadAllText(DB);
        Console.WriteLine($"[LOAD] Read {json.Length} chars from file");
        
        if (string.IsNullOrWhiteSpace(json) || json == "[]")
        {
            Console.WriteLine("[LOAD] Empty or null JSON, returning empty list");
            return new List<User>();
        }
        
        var users = JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        Console.WriteLine($"[LOAD] Successfully loaded {users.Count} users");
        
        foreach (var u in users.Take(5))
        {
            Console.WriteLine($"[LOAD]   - {u.Username} ({u.Email}) from {u.IP}");
        }
        
        return users;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[LOAD] ERROR: {ex.Message}");
        return new List<User>();
    }
}

// Save users to file
void Save(List<User> users)
{
    try
    {
        Console.WriteLine($"[SAVE] Attempting to save {users.Count} users");
        
        var json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
        Console.WriteLine($"[SAVE] Serialized to {json.Length} chars");
        
        File.WriteAllText(DB, json);
        Console.WriteLine($"[SAVE] Written to: {Path.GetFullPath(DB)}");
        
        // Verify it was written
        if (File.Exists(DB))
        {
            var fileSize = new FileInfo(DB).Length;
            Console.WriteLine($"[SAVE] Verified: File exists, size = {fileSize} bytes");
        }
        else
        {
            Console.WriteLine("[SAVE] ERROR: File doesn't exist after write!");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[SAVE] ERROR: {ex.Message}");
        Console.WriteLine($"[SAVE] Stack trace: {ex.StackTrace}");
    }
}

// Register
app.MapPost("/api/register", (User user) =>
{
    Console.WriteLine("╔════════════════════════════════════════╗");
    Console.WriteLine("║         NEW REGISTRATION REQUEST       ║");
    Console.WriteLine("╚════════════════════════════════════════╝");
    Console.WriteLine($"[REGISTER] Username: {user.Username}");
    Console.WriteLine($"[REGISTER] Email: {user.Email}");
    Console.WriteLine($"[REGISTER] IP: {user.IP}");
    Console.WriteLine($"[REGISTER] Password length: {user.Password?.Length ?? 0}");
    
    try
    {
        Console.WriteLine("[REGISTER] Loading existing users...");
        var users = Load();
        Console.WriteLine($"[REGISTER] Currently {users.Count} users in database");
        
        // Check if username exists
        if (users.Any(u => u.Username == user.Username))
        {
            Console.WriteLine($"[REGISTER] FAILED - username '{user.Username}' already exists");
            return Results.Json(new { success = false, message = "Username exists" });
        }
        
        Console.WriteLine("[REGISTER] Username is unique, proceeding...");
        user.RegisteredAt = DateTime.Now;
        Console.WriteLine($"[REGISTER] Set RegisteredAt: {user.RegisteredAt}");
        
        users.Add(user);
        Console.WriteLine($"[REGISTER] Added to list, now {users.Count} users");
        
        Console.WriteLine("[REGISTER] Saving to database...");
        Save(users);
        
        Console.WriteLine("[REGISTER] ✅ SUCCESS!");
        Console.WriteLine($"[REGISTER] User '{user.Username}' registered successfully");
        Console.WriteLine("════════════════════════════════════════\n");
        
        return Results.Json(new { success = true });
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[REGISTER] ❌ EXCEPTION: {ex.Message}");
        Console.WriteLine($"[REGISTER] Stack trace: {ex.StackTrace}");
        return Results.Json(new { success = false, message = ex.Message });
    }
});

// Login
app.MapPost("/api/login", async (HttpRequest request) =>
{
    Console.WriteLine("╔════════════════════════════════════════╗");
    Console.WriteLine("║            LOGIN REQUEST               ║");
    Console.WriteLine("╚════════════════════════════════════════╝");
    
    try
    {
        var loginData = await JsonSerializer.DeserializeAsync<LoginRequest>(request.Body);
        
        if (loginData == null || string.IsNullOrEmpty(loginData.Username) || string.IsNullOrEmpty(loginData.Password))
        {
            Console.WriteLine("[LOGIN] ❌ Missing username or password");
            return Results.Json(new { success = false, message = "Username and password required" });
        }
        
        Console.WriteLine($"[LOGIN] Username: {loginData.Username}");
        Console.WriteLine($"[LOGIN] Password length: {loginData.Password.Length}");
        
        var users = Load();
        Console.WriteLine($"[LOGIN] Checking against {users.Count} users in database");
        
        var user = users.FirstOrDefault(u => u.Username == loginData.Username);
        
        if (user == null)
        {
            Console.WriteLine($"[LOGIN] ❌ User '{loginData.Username}' not found");
            return Results.Json(new { success = false, message = "Invalid username or password" });
        }
        
        Console.WriteLine($"[LOGIN] User found: {user.Username}");
        Console.WriteLine($"[LOGIN] Stored password: {user.Password.Substring(0, Math.Min(3, user.Password.Length))}***");
        Console.WriteLine($"[LOGIN] Input password: {loginData.Password.Substring(0, Math.Min(3, loginData.Password.Length))}***");
        
        if (user.Password == loginData.Password)
        {
            Console.WriteLine($"[LOGIN] ✅ SUCCESS - User '{loginData.Username}' logged in");
            Console.WriteLine("════════════════════════════════════════\n");
            return Results.Json(new { success = true, message = "Login successful" });
        }
        else
        {
            Console.WriteLine("[LOGIN] ❌ Password mismatch");
            Console.WriteLine("════════════════════════════════════════\n");
            return Results.Json(new { success = false, message = "Invalid username or password" });
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[LOGIN] ❌ EXCEPTION: {ex.Message}");
        Console.WriteLine("════════════════════════════════════════\n");
        return Results.Json(new { success = false, message = ex.Message });
    }
});

// Get all users
app.MapGet("/api/admin/users", () =>
{
    var users = Load();
    Console.WriteLine($"[GET USERS] Returning {users.Count} users");
    return Results.Json(users);
});

// Get stats
app.MapGet("/api/admin/stats", () =>
{
    var users = Load();
    var stats = new
    {
        totalUsers = users.Count,
        todayRegistrations = users.Count(u => u.RegisteredAt.Date == DateTime.Today)
    };
    Console.WriteLine($"[STATS] Total: {stats.totalUsers}, Today: {stats.todayRegistrations}");
    return Results.Json(stats);
});

// === ADMIN ACTIONS ===

// Delete user
app.MapDelete("/api/admin/user/{username}", (string username) =>
{
    Console.WriteLine($"[DELETE] Request to delete user: {username}");
    
    try
    {
        var users = Load();
        var userToDelete = users.FirstOrDefault(u => u.Username == username);
        
        if (userToDelete == null)
        {
            Console.WriteLine($"[DELETE] User not found: {username}");
            return Results.Json(new { success = false, message = "User not found" });
        }
        
        users.Remove(userToDelete);
        Save(users);
        
        Console.WriteLine($"[DELETE] ✅ User deleted: {username}");
        return Results.Json(new { success = true });
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[DELETE] ❌ Error: {ex.Message}");
        return Results.Json(new { success = false, message = ex.Message });
    }
});

// Change username
app.MapPut("/api/admin/user/{username}/username", async (string username, HttpRequest request) =>
{
    Console.WriteLine($"[CHANGE USERNAME] Request for user: {username}");
    
    try
    {
        var body = await JsonSerializer.DeserializeAsync<ChangeUsernameRequest>(request.Body);
        
        if (string.IsNullOrEmpty(body?.newUsername))
        {
            return Results.Json(new { success = false, message = "New username is required" });
        }
        
        var users = Load();
        var user = users.FirstOrDefault(u => u.Username == username);
        
        if (user == null)
        {
            Console.WriteLine($"[CHANGE USERNAME] User not found: {username}");
            return Results.Json(new { success = false, message = "User not found" });
        }
        
        // Check if new username already exists
        if (users.Any(u => u.Username == body.newUsername))
        {
            Console.WriteLine($"[CHANGE USERNAME] Username already exists: {body.newUsername}");
            return Results.Json(new { success = false, message = "Username already exists" });
        }
        
        user.Username = body.newUsername;
        Save(users);
        
        Console.WriteLine($"[CHANGE USERNAME] ✅ Changed: {username} → {body.newUsername}");
        return Results.Json(new { success = true });
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[CHANGE USERNAME] ❌ Error: {ex.Message}");
        return Results.Json(new { success = false, message = ex.Message });
    }
});

// Change password
app.MapPut("/api/admin/user/{username}/password", async (string username, HttpRequest request) =>
{
    Console.WriteLine($"[CHANGE PASSWORD] Request for user: {username}");
    
    try
    {
        var body = await JsonSerializer.DeserializeAsync<ChangePasswordRequest>(request.Body);
        
        if (string.IsNullOrEmpty(body?.newPassword))
        {
            return Results.Json(new { success = false, message = "New password is required" });
        }
        
        var users = Load();
        var user = users.FirstOrDefault(u => u.Username == username);
        
        if (user == null)
        {
            Console.WriteLine($"[CHANGE PASSWORD] User not found: {username}");
            return Results.Json(new { success = false, message = "User not found" });
        }
        
        user.Password = body.newPassword;
        Save(users);
        
        Console.WriteLine($"[CHANGE PASSWORD] ✅ Password changed for: {username}");
        return Results.Json(new { success = true });
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[CHANGE PASSWORD] ❌ Error: {ex.Message}");
        return Results.Json(new { success = false, message = ex.Message });
    }
});

Console.WriteLine("╔════════════════════════════════════════╗");
Console.WriteLine("║   🔥 BACKEND RUNNING 🔥               ║");
Console.WriteLine("║   http://localhost:5000               ║");
Console.WriteLine("║   Panel: /panel.html                  ║");
Console.WriteLine("╚════════════════════════════════════════╝");
Console.WriteLine($"📂 Database: {DB}");

var initialUsers = Load();
Console.WriteLine($"📊 Users in database: {initialUsers.Count}");

app.Run("http://localhost:5000");

// User model
public class User
{
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public string IP { get; set; } = "";
    public DateTime RegisteredAt { get; set; }
}

// Request models for admin actions
public class ChangeUsernameRequest
{
    public string newUsername { get; set; } = "";
}

public class ChangePasswordRequest
{
    public string newPassword { get; set; } = "";
}

// Login request model
public class LoginRequest
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}
