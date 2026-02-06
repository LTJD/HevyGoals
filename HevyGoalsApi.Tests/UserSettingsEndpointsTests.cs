using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using HevyGoalsApi.Models;
using Microsoft.Extensions.DependencyInjection;
using HevyGoalsApi.Data;

namespace HevyGoalsApi.Tests;

public class UserSettingsEndpointsTests : IClassFixture<HevyGoalsApiFactory>
{
    private readonly HttpClient _client;
    private readonly HevyGoalsApiFactory _factory;

    public UserSettingsEndpointsTests(HevyGoalsApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task<User> CreateTestUser(string name = "Test User", string email = "test@example.com")
    {
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<HevyGoalsDbContext>();

        var user = new User
        {
            Name = name,
            Email = email,
            AuthProvider = "Google",
            ProviderUserId = Guid.NewGuid().ToString(),
            CreatedAt = DateTime.UtcNow
        };

        dbContext.Users.Add(user);

        var settings = new UserSettings
        {
            UserId = user.Id,
            UIPreferences = new UIPreferences()
        };

        dbContext.UserSettings.Add(settings);
        await dbContext.SaveChangesAsync();

        return user;
    }

    [Fact]
    public async Task GetUserSettings_ReturnsSettings_WhenUserExists()
    {
        // Arrange
        var user = await CreateTestUser();

        // Act
        var response = await _client.GetAsync($"/users/{user.Id.Value}/settings");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var settings = await response.Content.ReadFromJsonAsync<UserSettings>();
        settings.Should().NotBeNull();
        settings!.UserId.Value.Should().Be(user.Id.Value);
        settings.UIPreferences.Should().NotBeNull();
        settings.UIPreferences.Theme.Should().Be("light");
    }

    [Fact]
    public async Task GetUserSettings_ReturnsNotFound_WhenUserDoesNotExist()
    {
        // Act
        var response = await _client.GetAsync("/users/507f1f77bcf86cd799439011/settings");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateUserSettings_UpdatesSettings_WhenUserExists()
    {
        // Arrange
        var user = await CreateTestUser();

        var updatedSettings = new UserSettings
        {
            UserId = user.Id,
            PersonalToken = "test-token-123",
            UIPreferences = new UIPreferences
            {
                Theme = "dark",
                Language = "es",
                ShowCompletedGoals = false,
                DefaultView = "list"
            }
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/users/{user.Id.Value}/settings", updatedSettings);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var settings = await response.Content.ReadFromJsonAsync<UserSettings>();
        settings.Should().NotBeNull();
        settings!.PersonalToken.Should().Be("test-token-123");
        settings.UIPreferences.Theme.Should().Be("dark");
        settings.UIPreferences.Language.Should().Be("es");
        settings.UIPreferences.ShowCompletedGoals.Should().BeFalse();
        settings.UIPreferences.DefaultView.Should().Be("list");
    }

    [Fact]
    public async Task UpdateUIPreferences_UpdatesOnlyPreferences_WhenUserExists()
    {
        // Arrange
        var user = await CreateTestUser();

        // First set a personal token
        var initialSettings = new UserSettings
        {
            UserId = user.Id,
            PersonalToken = "original-token",
            UIPreferences = new UIPreferences { Theme = "light" }
        };
        await _client.PutAsJsonAsync($"/users/{user.Id.Value}/settings", initialSettings);

        // Update only UI preferences
        var newPreferences = new UIPreferences
        {
            Theme = "dark",
            Language = "fr",
            ShowCompletedGoals = true,
            DefaultView = "grid"
        };

        // Act
        var response = await _client.PatchAsync($"/users/{user.Id.Value}/settings/ui-preferences", 
            JsonContent.Create(newPreferences));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var settings = await response.Content.ReadFromJsonAsync<UserSettings>();
        settings.Should().NotBeNull();
        settings!.PersonalToken.Should().Be("original-token"); // Token should remain unchanged
        settings.UIPreferences.Theme.Should().Be("dark");
        settings.UIPreferences.Language.Should().Be("fr");
    }

    [Fact]
    public async Task GetUser_ReturnsUser_WhenUserExists()
    {
        // Arrange
        var user = await CreateTestUser("John Doe", "john@example.com");

        // Act
        var response = await _client.GetAsync($"/users/{user.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("John Doe");
        content.Should().Contain("john@example.com");
    }

    [Fact]
    public async Task GetUser_ReturnsNotFound_WhenUserDoesNotExist()
    {
        // Act
        var response = await _client.GetAsync("/users/507f1f77bcf86cd799439011");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
