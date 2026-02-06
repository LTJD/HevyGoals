using HevyGoalsApi.Data;
using HevyGoalsApi.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Add Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.LoginPath = "/auth/login";
    options.LogoutPath = "/auth/logout";
})
.AddGoogle(options =>
{
    options.ClientId = builder.Configuration["Authentication:Google:ClientId"] ?? "";
    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"] ?? "";
    options.CallbackPath = "/auth/google-callback";
    options.SaveTokens = true;
});

builder.Services.AddAuthorization();

// Configure MongoDB
var mongoConnectionString = builder.Configuration.GetSection("MongoDB:ConnectionString").Value;
var mongoDatabaseName = builder.Configuration.GetSection("MongoDB:DatabaseName").Value;

builder.Services.AddDbContext<HevyGoalsDbContext>(options =>
    options.UseMongoDB(new MongoClient(mongoConnectionString), mongoDatabaseName!));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowFrontend");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

// Goals endpoints
app.MapGet("/goals", async (HevyGoalsDbContext dbContext) => 
{
    var goals = await dbContext.Goals.ToListAsync();
    return Results.Ok(goals);
})
.WithName("GetGoals");

app.MapGet("/goals/{id}", async (string id, HevyGoalsDbContext dbContext) =>
{
    var goalId = new GoalId(id);
    var goal = await dbContext.Goals.FindAsync(goalId);
    return goal is not null ? Results.Ok(goal) : Results.NotFound();
})
.WithName("GetGoalById");

app.MapPost("/goals", async (Goal goal, HevyGoalsDbContext dbContext) =>
{
    dbContext.Goals.Add(goal);
    await dbContext.SaveChangesAsync();
    return Results.Created($"/goals/{goal.Id}", goal);
})
.WithName("AddGoal");

app.MapPut("/goals/{id}", async (string id, Goal goal, HevyGoalsDbContext dbContext) =>
{
    var goalId = new GoalId(id);
    var existingGoal = await dbContext.Goals.FindAsync(goalId);
    if (existingGoal is null)
        return Results.NotFound();
    
    goal.Id = goalId;
    dbContext.Goals.Update(goal);
    await dbContext.SaveChangesAsync();
    return Results.NoContent();
})
.WithName("UpdateGoal");

app.MapDelete("/goals/{id}", async (string id, HevyGoalsDbContext dbContext) =>
{
    var goalId = new GoalId(id);
    var goal = await dbContext.Goals.FindAsync(goalId);
    if (goal is null)
        return Results.NotFound();
    
    dbContext.Goals.Remove(goal);
    await dbContext.SaveChangesAsync();
    return Results.NoContent();
})
.WithName("DeleteGoal");

// Authentication endpoints
app.MapGet("/auth/login", () =>
{
    return Results.Challenge(
        properties: new Microsoft.AspNetCore.Authentication.AuthenticationProperties
        {
            RedirectUri = "/auth/success"
        },
        authenticationSchemes: new[] { GoogleDefaults.AuthenticationScheme }
    );
})
.WithName("Login");

app.MapGet("/auth/google-callback", async (HttpContext context, HevyGoalsDbContext dbContext) =>
{
    var result = await context.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    
    if (!result.Succeeded)
        return Results.Redirect("/auth/login");
    
    var claims = result.Principal?.Claims;
    var email = claims?.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Email)?.Value;
    var name = claims?.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Name)?.Value;
    var nameIdentifier = claims?.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
    var picture = claims?.FirstOrDefault(c => c.Type == "picture")?.Value;
    
    if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(nameIdentifier))
        return Results.BadRequest(new { message = "Unable to retrieve user information from provider" });
    
    // Check if user exists
    var user = await dbContext.Users
        .FirstOrDefaultAsync(u => u.Email == email && u.AuthProvider == "Google");
    
    if (user is null)
    {
        // Create new user
        user = new User
        {
            Name = name ?? email,
            Email = email,
            AuthProvider = "Google",
            ProviderUserId = nameIdentifier,
            ProfilePictureUrl = picture,
            CreatedAt = DateTime.UtcNow
        };
        
        dbContext.Users.Add(user);
        
        // Create default settings
        var settings = new UserSettings
        {
            UserId = user.Id,
            UIPreferences = new UIPreferences()
        };
        
        dbContext.UserSettings.Add(settings);
    }
    
    user.LastLoginAt = DateTime.UtcNow;
    await dbContext.SaveChangesAsync();
    
    return Results.Redirect($"/auth/success?userId={user.Id}");
})
.WithName("GoogleCallback");

app.MapGet("/auth/success", () =>
{
    return Results.Ok(new { message = "Authentication successful" });
})
.WithName("AuthSuccess");

app.MapPost("/auth/logout", async (HttpContext context) =>
{
    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Ok(new { message = "Logged out successfully" });
})
.WithName("Logout");

app.MapGet("/auth/me", async (HttpContext context, HevyGoalsDbContext dbContext) =>
{
    var result = await context.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    
    if (!result.Succeeded)
        return Results.Unauthorized();
    
    var email = result.Principal?.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Email)?.Value;
    
    if (string.IsNullOrEmpty(email))
        return Results.Unauthorized();
    
    var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
    
    if (user is null)
        return Results.NotFound();
    
    return Results.Ok(new { user.Id, user.Name, user.Email, user.ProfilePictureUrl, user.LastLoginAt });
})
.WithName("GetCurrentUser");

app.MapGet("/users/{id}", async (string id, HevyGoalsDbContext dbContext) =>
{
    var userId = new UserId(id);
    var user = await dbContext.Users.FindAsync(userId);
    
    if (user is null)
        return Results.NotFound();
    
    return Results.Ok(new { user.Id, user.Name, user.Email, user.ProfilePictureUrl, user.CreatedAt, user.LastLoginAt });
})
.WithName("GetUser");

// User Settings endpoints
app.MapGet("/users/{userId}/settings", async (string userId, HevyGoalsDbContext dbContext) =>
{
    var userIdObj = new UserId(userId);
    var settings = await dbContext.UserSettings
        .FirstOrDefaultAsync(s => s.UserId == userIdObj);
    
    if (settings is null)
        return Results.NotFound();
    
    return Results.Ok(settings);
})
.WithName("GetUserSettings");

app.MapPut("/users/{userId}/settings", async (string userId, UserSettings updatedSettings, HevyGoalsDbContext dbContext) =>
{
    var userIdObj = new UserId(userId);
    var settings = await dbContext.UserSettings
        .FirstOrDefaultAsync(s => s.UserId == userIdObj);
    
    if (settings is null)
        return Results.NotFound();
    
    settings.PersonalToken = updatedSettings.PersonalToken;
    settings.UIPreferences = updatedSettings.UIPreferences;
    
    await dbContext.SaveChangesAsync();
    return Results.Ok(settings);
})
.WithName("UpdateUserSettings");

app.MapPatch("/users/{userId}/settings/ui-preferences", async (string userId, UIPreferences preferences, HevyGoalsDbContext dbContext) =>
{
    var userIdObj = new UserId(userId);
    var settings = await dbContext.UserSettings
        .FirstOrDefaultAsync(s => s.UserId == userIdObj);
    
    if (settings is null)
        return Results.NotFound();
    
    settings.UIPreferences = preferences;
    await dbContext.SaveChangesAsync();
    
    return Results.Ok(settings);
})
.WithName("UpdateUIPreferences");

await app.RunAsync();

// Make Program class accessible to tests
public partial class Program { }

