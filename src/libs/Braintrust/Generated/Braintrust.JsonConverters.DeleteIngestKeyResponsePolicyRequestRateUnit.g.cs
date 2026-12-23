#nullable enable

namespace Braintrust.JsonConverters
{
    /// <inheritdoc />
    public sealed class DeleteIngestKeyResponsePolicyRequestRateUnitJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Braintrust.DeleteIngestKeyResponsePolicyRequestRateUnit>
    {
        /// <inheritdoc />
        public override global::Braintrust.DeleteIngestKeyResponsePolicyRequestRateUnit Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Braintrust.DeleteIngestKeyResponsePolicyRequestRateUnitExtensions.ToEnum(stringValue) ?? default;
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Braintrust.DeleteIngestKeyResponsePolicyRequestRateUnit)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Braintrust.DeleteIngestKeyResponsePolicyRequestRateUnit);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Braintrust.DeleteIngestKeyResponsePolicyRequestRateUnit value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            writer.WriteStringValue(global::Braintrust.DeleteIngestKeyResponsePolicyRequestRateUnitExtensions.ToValueString(value));
        }
    }
}
