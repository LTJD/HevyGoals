using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Serializers;

namespace HevyGoalsApi.Models;

public class UserSettings
{
    [BsonId]
    public UserSettingsId Id { get; set; } = new();
    public UserId UserId { get; set; } = null!;
    public string? PersonalToken { get; set; }
    public UIPreferences UIPreferences { get; set; } = new();
}

public class UIPreferences
{
    public string Theme { get; set; } = "light"; // light, dark
    public string Language { get; set; } = "en";
    public bool ShowCompletedGoals { get; set; } = true;
    public string DefaultView { get; set; } = "grid"; // grid, list
}

[BsonSerializer(typeof(UserSettingsIdSerializer))]
public record UserSettingsId
{
    public string Value { get; init; }

    public UserSettingsId()
    {
        Value = ObjectId.GenerateNewId().ToString();
    }

    public UserSettingsId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("UserSettingsId cannot be null or empty", nameof(value));
        
        Value = value;
    }

    public static implicit operator string(UserSettingsId settingsId) => settingsId.Value;
    public static implicit operator UserSettingsId(string value) => new(value);

    public override string ToString() => Value;
}

public class UserSettingsIdSerializer : SerializerBase<UserSettingsId>
{
    public override UserSettingsId Deserialize(MongoDB.Bson.Serialization.BsonDeserializationContext context, MongoDB.Bson.Serialization.BsonDeserializationArgs args)
    {
        var value = context.Reader.ReadObjectId().ToString();
        return new UserSettingsId(value);
    }

    public override void Serialize(MongoDB.Bson.Serialization.BsonSerializationContext context, MongoDB.Bson.Serialization.BsonSerializationArgs args, UserSettingsId value)
    {
        context.Writer.WriteObjectId(ObjectId.Parse(value.Value));
    }
}
