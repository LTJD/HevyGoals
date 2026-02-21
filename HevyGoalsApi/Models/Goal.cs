using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Serializers;

namespace HevyGoalsApi.Models;

public class Goal
{
    [BsonId]
    public GoalId Id { get; set; } = new();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime TargetDate { get; set; }
    public DateTime? StartDate { get; set; }
    public GoalType Type { get; set; }
    public int TargetValue { get; set; }
    public int? CurrentValue { get; set; }
    public bool IsCompleted { get; set; }
    
    public Goal Create(string name, string description, DateTime targetDate, GoalType type, int targetValue)
    {
        Name = name;
        Description = description;
        TargetDate = targetDate;
        Type = type;
        TargetValue = targetValue;
        IsCompleted = false;
        return this;
    }

}

public record CreateGoalRequest(
    string Name,
    string Description,
    DateTime TargetDate,
    GoalType Type,
    int TargetValue,
    DateTime? StartDate = null
);

public enum GoalType
{
    NrOfWorkouts,
    MinutesTrained,
    MaxWeightLifted,
    MaxRepetitions,
    OneRepMax,
}

[BsonSerializer(typeof(GoalIdSerializer))]
public record GoalId
{
    public string Value { get; init; }

    public GoalId()
    {
        Value = ObjectId.GenerateNewId().ToString();
    }

    public GoalId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("GoalId cannot be null or empty", nameof(value));
        
        Value = value;
    }

    public static implicit operator string(GoalId goalId) => goalId.Value;
    public static implicit operator GoalId(string value) => new(value);

    public override string ToString() => Value;
}

public class GoalIdSerializer : MongoDB.Bson.Serialization.Serializers.SerializerBase<GoalId>
{
    public override GoalId Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
    {
        var value = context.Reader.ReadObjectId().ToString();
        return new GoalId(value);
    }

    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, GoalId value)
    {
        context.Writer.WriteObjectId(ObjectId.Parse(value.Value));
    }
}