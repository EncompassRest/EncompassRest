using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EncompassRest.Utilities
{
    /// <summary>
    /// Reads a JSON string or a JSON object/array into a string. Objects are stored as raw JSON so later serializations write them back as objects.
    /// </summary>
    internal sealed class JsonValueOrStringConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType) => objectType == typeof(string);

        public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
        {
            switch (reader.TokenType)
            {
                case JsonToken.Null:
                    return null;
                case JsonToken.String:
                    return reader.Value?.ToString();
                default:
                    return JToken.Load(reader).ToString(Formatting.None);
            }
        }

        public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
        {
            var text = value as string;
            if (text != null)
            {
                var trimmed = text.TrimStart();
                if (trimmed.StartsWith("{", StringComparison.Ordinal) || trimmed.StartsWith("[", StringComparison.Ordinal))
                {
                    try
                    {
                        JToken.Parse(text).WriteTo(writer);
                        return;
                    }
                    catch (JsonReaderException)
                    {
                    }
                }
            }
            writer.WriteValue(text);
        }
    }
}
