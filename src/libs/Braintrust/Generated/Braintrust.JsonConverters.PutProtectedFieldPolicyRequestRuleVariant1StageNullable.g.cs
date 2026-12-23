#nullable enable

namespace Braintrust.JsonConverters
{
    /// <inheritdoc />
    public sealed class PutProtectedFieldPolicyRequestRuleVariant1StageNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Braintrust.PutProtectedFieldPolicyRequestRuleVariant1Stage?>
    {
        /// <inheritdoc />
        public override global::Braintrust.PutProtectedFieldPolicyRequestRuleVariant1Stage? Read(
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
                        return global::Braintrust.PutProtectedFieldPolicyRequestRuleVariant1StageExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Braintrust.PutProtectedFieldPolicyRequestRuleVariant1Stage)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Braintrust.PutProtectedFieldPolicyRequestRuleVariant1Stage?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Braintrust.PutProtectedFieldPolicyRequestRuleVariant1Stage? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Braintrust.PutProtectedFieldPolicyRequestRuleVariant1StageExtensions.ToValueString(value.Value));
            }
        }
    }
}
