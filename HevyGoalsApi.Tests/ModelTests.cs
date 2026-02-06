using FluentAssertions;
using HevyGoalsApi.Models;
using MongoDB.Bson;

namespace HevyGoalsApi.Tests;

public class ModelTests
{
    [Fact]
    public void GoalId_GeneratesValidId_WhenCreatedWithoutParameter()
    {
        // Act
        var goalId = new GoalId();

        // Assert
        goalId.Should().NotBeNull();
        goalId.Value.Should().NotBeNullOrEmpty();
        ObjectId.TryParse(goalId.Value, out _).Should().BeTrue();
    }

    [Fact]
    public void GoalId_AcceptsValidString_WhenCreatedWithParameter()
    {
        // Arrange
        var validObjectId = ObjectId.GenerateNewId().ToString();

        // Act
        var goalId = new GoalId(validObjectId);

        // Assert
        goalId.Value.Should().Be(validObjectId);
    }

    [Fact]
    public void GoalId_ThrowsException_WhenCreatedWithInvalidString()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => new GoalId(""));
        exception.Message.Should().Contain("GoalId cannot be null or empty");
    }

    [Fact]
    public void UserId_GeneratesValidId_WhenCreatedWithoutParameter()
    {
        // Act
        var userId = new UserId();

        // Assert
        userId.Should().NotBeNull();
        userId.Value.Should().NotBeNullOrEmpty();
        ObjectId.TryParse(userId.Value, out _).Should().BeTrue();
    }

    [Fact]
    public void Goal_Create_SetsPropertiesCorrectly()
    {
        // Arrange
        var goal = new Goal();
        var targetDate = DateTime.UtcNow.AddDays(30);

        // Act
        goal.Create("Fitness Goal", "Get stronger", targetDate, GoalType.MaxWeightLifted, 100);

        // Assert
        goal.Name.Should().Be("Fitness Goal");
        goal.Description.Should().Be("Get stronger");
        goal.TargetDate.Should().Be(targetDate);
        goal.Type.Should().Be(GoalType.MaxWeightLifted);
        goal.TargetValue.Should().Be(100);
        goal.IsCompleted.Should().BeFalse();
    }

    [Fact]
    public void UIPreferences_HasDefaultValues()
    {
        // Act
        var preferences = new UIPreferences();

        // Assert
        preferences.Theme.Should().Be("light");
        preferences.Language.Should().Be("en");
        preferences.ShowCompletedGoals.Should().BeTrue();
        preferences.DefaultView.Should().Be("grid");
    }

    [Fact]
    public void User_CreatedAt_IsSetByDefault()
    {
        // Arrange
        var before = DateTime.UtcNow.AddSeconds(-1);

        // Act
        var user = new User();
        var after = DateTime.UtcNow.AddSeconds(1);

        // Assert
        user.CreatedAt.Should().BeAfter(before);
        user.CreatedAt.Should().BeBefore(after);
    }

    [Theory]
    [InlineData(GoalType.NrOfWorkouts)]
    [InlineData(GoalType.MinutesTrained)]
    [InlineData(GoalType.MaxWeightLifted)]
    [InlineData(GoalType.Flexibility)]
    [InlineData(GoalType.GeneralFitness)]
    public void GoalType_AllValuesAreValid(GoalType goalType)
    {
        // Arrange & Act
        var goal = new Goal { Type = goalType };

        // Assert
        goal.Type.Should().Be(goalType);
        Enum.IsDefined(typeof(GoalType), goalType).Should().BeTrue();
    }
}
