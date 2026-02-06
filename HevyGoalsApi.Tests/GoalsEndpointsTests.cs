using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using HevyGoalsApi.Models;
using Microsoft.Extensions.DependencyInjection;
using HevyGoalsApi.Data;

namespace HevyGoalsApi.Tests;

public class GoalsEndpointsTests : IClassFixture<HevyGoalsApiFactory>
{
    private readonly HttpClient _client;
    private readonly HevyGoalsApiFactory _factory;

    public GoalsEndpointsTests(HevyGoalsApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetGoals_ReturnsEmptyList_WhenNoGoalsExist()
    {
        // Act
        var response = await _client.GetAsync("/goals");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var goals = await response.Content.ReadFromJsonAsync<List<Goal>>();
        goals.Should().NotBeNull();
        goals.Should().BeEmpty();
    }

    [Fact]
    public async Task CreateGoal_ReturnsCreated_WithValidGoal()
    {
        // Arrange
        var newGoal = new Goal
        {
            Name = "Test Goal",
            Description = "Test Description",
            TargetDate = DateTime.UtcNow.AddDays(30),
            Type = GoalType.NrOfWorkouts,
            TargetValue = 20,
            CurrentValue = 0,
            IsCompleted = false
        };

        // Act
        var response = await _client.PostAsJsonAsync("/goals", newGoal);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();
        
        var createdGoal = await response.Content.ReadFromJsonAsync<Goal>();
        createdGoal.Should().NotBeNull();
        createdGoal!.Name.Should().Be("Test Goal");
        createdGoal.Description.Should().Be("Test Description");
    }

    [Fact]
    public async Task GetGoalById_ReturnsGoal_WhenGoalExists()
    {
        // Arrange - Create a goal first
        var newGoal = new Goal
        {
            Name = "Specific Goal",
            Description = "For retrieval test",
            TargetDate = DateTime.UtcNow.AddDays(15),
            Type = GoalType.MinutesTrained,
            TargetValue = 300,
            IsCompleted = false
        };

        var createResponse = await _client.PostAsJsonAsync("/goals", newGoal);
        var createdGoal = await createResponse.Content.ReadFromJsonAsync<Goal>();

        // Act
        var response = await _client.GetAsync($"/goals/{createdGoal!.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var retrievedGoal = await response.Content.ReadFromJsonAsync<Goal>();
        retrievedGoal.Should().NotBeNull();
        retrievedGoal!.Name.Should().Be("Specific Goal");
        retrievedGoal.Id.Value.Should().Be(createdGoal.Id.Value);
    }

    [Fact]
    public async Task GetGoalById_ReturnsNotFound_WhenGoalDoesNotExist()
    {
        // Act
        var response = await _client.GetAsync("/goals/507f1f77bcf86cd799439011");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateGoal_UpdatesGoal_WhenGoalExists()
    {
        // Arrange - Create a goal first
        var newGoal = new Goal
        {
            Name = "Original Name",
            Description = "Original Description",
            TargetDate = DateTime.UtcNow.AddDays(20),
            Type = GoalType.GeneralFitness,
            TargetValue = 10,
            IsCompleted = false
        };

        var createResponse = await _client.PostAsJsonAsync("/goals", newGoal);
        var createdGoal = await createResponse.Content.ReadFromJsonAsync<Goal>();

        // Update the goal
        createdGoal!.Name = "Updated Name";
        createdGoal.Description = "Updated Description";
        createdGoal.CurrentValue = 5;

        // Act
        var response = await _client.PutAsJsonAsync($"/goals/{createdGoal.Id.Value}", createdGoal);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verify the update
        var getResponse = await _client.GetAsync($"/goals/{createdGoal.Id.Value}");
        var updatedGoal = await getResponse.Content.ReadFromJsonAsync<Goal>();
        updatedGoal!.Name.Should().Be("Updated Name");
        updatedGoal.Description.Should().Be("Updated Description");
        updatedGoal.CurrentValue.Should().Be(5);
    }

    [Fact]
    public async Task DeleteGoal_DeletesGoal_WhenGoalExists()
    {
        // Arrange - Create a goal first
        var newGoal = new Goal
        {
            Name = "Goal to Delete",
            Description = "This will be deleted",
            TargetDate = DateTime.UtcNow.AddDays(10),
            Type = GoalType.MaxWeightLifted,
            TargetValue = 150,
            IsCompleted = false
        };

        var createResponse = await _client.PostAsJsonAsync("/goals", newGoal);
        var createdGoal = await createResponse.Content.ReadFromJsonAsync<Goal>();

        // Act
        var deleteResponse = await _client.DeleteAsync($"/goals/{createdGoal!.Id.Value}");

        // Assert
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verify deletion
        var getResponse = await _client.GetAsync($"/goals/{createdGoal.Id.Value}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetGoals_ReturnsMultipleGoals_WhenGoalsExist()
    {
        // Arrange - Create multiple goals
        using (var scope = _factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<HevyGoalsDbContext>();
            
            // Clear any existing data
            dbContext.Goals.RemoveRange(dbContext.Goals);
            await dbContext.SaveChangesAsync();

            // Add test goals
            var goals = new[]
            {
                new Goal { Name = "Goal 1", Description = "First", TargetDate = DateTime.UtcNow.AddDays(5), Type = GoalType.NrOfWorkouts, TargetValue = 10 },
                new Goal { Name = "Goal 2", Description = "Second", TargetDate = DateTime.UtcNow.AddDays(10), Type = GoalType.MinutesTrained, TargetValue = 200 },
                new Goal { Name = "Goal 3", Description = "Third", TargetDate = DateTime.UtcNow.AddDays(15), Type = GoalType.Flexibility, TargetValue = 5 }
            };

            dbContext.Goals.AddRange(goals);
            await dbContext.SaveChangesAsync();
        }

        // Act
        var response = await _client.GetAsync("/goals");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var retrievedGoals = await response.Content.ReadFromJsonAsync<List<Goal>>();
        retrievedGoals.Should().NotBeNull();
        retrievedGoals.Should().HaveCount(3);
        retrievedGoals.Should().Contain(g => g.Name == "Goal 1");
        retrievedGoals.Should().Contain(g => g.Name == "Goal 2");
        retrievedGoals.Should().Contain(g => g.Name == "Goal 3");
    }
}
