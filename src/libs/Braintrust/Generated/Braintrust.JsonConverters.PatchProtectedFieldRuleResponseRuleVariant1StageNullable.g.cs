#nullable enable

namespace Braintrust.JsonConverters
{
    /// <inheritdoc />
    public sealed class PatchProtectedFieldRuleResponseRuleVariant1StageNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Braintrust.PatchProtectedFieldRuleResponseRuleVariant1Stage?>
    {
        /// <inheritdoc />
        public override global::Braintrust.PatchProtectedFieldRuleResponseRuleVariant1Stage? Read(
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
                        return global::Braintrust.PatchProtectedFieldRuleResponseRuleVariant1StageExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Braintrust.PatchProtectedFieldRuleResponseRuleVariant1Stage)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Braintrust.PatchProtectedFieldRuleResponseRuleVariant1Stage?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Braintrust.PatchProtectedFieldRuleResponseRuleVariant1Stage? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Braintrust.PatchProtectedFieldRuleResponseRuleVariant1StageExtensions.ToValueString(value.Value));
            }
        }
    }
}
