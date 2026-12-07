using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EncompassRest.LoanPipeline
{
    /// <summary>
    /// LoanPipelineData
    /// </summary>
    [JsonConverter(typeof(LoanPipelineDataConverter))]
    public sealed class LoanPipelineData : ExtensibleObject
    {
        private Dictionary<string, string?>? _fields;

        /// <summary>
        /// Loan id. V1 responses use <c>loanGuid</c>. V3 responses use <c>loanId</c>. Both are stored here.
        /// </summary>
#pragma warning disable CS8618 // Non-nullable field is uninitialized. Consider declaring as nullable.
        public string LoanGuid { get; set; }
#pragma warning restore CS8618 // Non-nullable field is uninitialized. Consider declaring as nullable.

        /// <summary>
        /// LoanPipelineData Fields
        /// </summary>
        public Dictionary<string, string?>? Fields
        {
            get => _fields;
            set => _fields = value?.Comparer == StringComparer.OrdinalIgnoreCase ? value : value != null ? new Dictionary<string, string?>(value, StringComparer.OrdinalIgnoreCase) : null;
        }
    }

    internal sealed class LoanPipelineDataConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType) => objectType == typeof(LoanPipelineData);

        public override bool CanWrite => false;

        public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            var obj = JObject.Load(reader);
            var loanGuid = obj["loanGuid"]?.Type == JTokenType.Null ? null : (string?)obj["loanGuid"];
            if (string.IsNullOrEmpty(loanGuid))
            {
                loanGuid = obj["loanId"]?.Type == JTokenType.Null ? null : (string?)obj["loanId"];
            }
            if (string.IsNullOrEmpty(loanGuid))
            {
                throw new JsonSerializationException("Loan pipeline item is missing loanGuid or loanId.");
            }

            var result = existingValue as LoanPipelineData ?? new LoanPipelineData();
            result.LoanGuid = loanGuid!;
            if (obj["fields"] is JObject fields)
            {
                result.Fields = fields.ToObject<Dictionary<string, string?>>(serializer);
            }
            foreach (var property in obj.Properties())
            {
                if (property.Name == "loanGuid" || property.Name == "loanId" || property.Name == "fields")
                {
                    continue;
                }
                result.ExtensionData[property.Name] = property.Value.Type == JTokenType.Null ? null : property.Value.ToObject<object>(serializer);
            }
            return result;
        }

        public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) => throw new NotSupportedException();
    }
}