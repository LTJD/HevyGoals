using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Serializers;

namespace HevyGoalsApi.Models;

public class User
{
    [BsonId]
    public UserId Id { get; set; } = new();
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? ProfilePictureUrl { get; set; }
    public string AuthProvider { get; set; } = string.Empty; // "Google", "Microsoft", etc.
    public string ProviderUserId { get; set; } = string.Empty; // The ID from the OAuth provider
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
    public List<Goal> Goals { get; set; } = new();

}

[BsonSerializer(typeof(UserIdSerializer))]
public record UserId
{
    public string Value { get; init; }

    public UserId()
    {
        Value = ObjectId.GenerateNewId().ToString();
    }

    public UserId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("UserId cannot be null or empty", nameof(value));
        
        Value = value;
    }

    public static implicit operator string(UserId userId) => userId.Value;
    public static implicit operator UserId(string value) => new(value);

    public override string ToString() => Value;
}

public class UserIdSerializer : SerializerBase<UserId>
{
    public override UserId Deserialize(MongoDB.Bson.Serialization.BsonDeserializationContext context, MongoDB.Bson.Serialization.BsonDeserializationArgs args)
    {
        var value = context.Reader.ReadObjectId().ToString();
        return new UserId(value);
    }

    public override void Serialize(MongoDB.Bson.Serialization.BsonSerializationContext context, MongoDB.Bson.Serialization.BsonSerializationArgs args, UserId value)
    {
        context.Writer.WriteObjectId(ObjectId.Parse(value.Value));
    }
}
