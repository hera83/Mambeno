using System.Text.Json;
using System.Text.Json.Serialization;

namespace api.Services.Mambeno;

/// <summary>
/// Læser et JSON-objekt, men returnerer null (i stedet for at kaste) hvis feltet er noget andet end et objekt,
/// fx når et plugin er slået fra og WordPress sender false eller et tomt array - så ét skævt felt ikke vælter
/// en hel batch.
/// </summary>
public sealed class LenientObjectJsonConverter<T> : JsonConverter<T?> where T : class
{
    public override bool HandleNull => true;

    public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
        {
            reader.Skip();
            return null;
        }

        return JsonSerializer.Deserialize<T>(ref reader, options);
    }

    public override void Write(Utf8JsonWriter writer, T? value, JsonSerializerOptions options)
        => JsonSerializer.Serialize(writer, value, options);
}
