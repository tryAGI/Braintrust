#nullable enable

namespace Braintrust.JsonConverters
{
    /// <inheritdoc />
    public sealed class GetProtectedFieldPolicyResponseRuleVariant2ActionNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Braintrust.GetProtectedFieldPolicyResponseRuleVariant2Action?>
    {
        /// <inheritdoc />
        public override global::Braintrust.GetProtectedFieldPolicyResponseRuleVariant2Action? Read(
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
                        return global::Braintrust.GetProtectedFieldPolicyResponseRuleVariant2ActionExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Braintrust.GetProtectedFieldPolicyResponseRuleVariant2Action)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Braintrust.GetProtectedFieldPolicyResponseRuleVariant2Action?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Braintrust.GetProtectedFieldPolicyResponseRuleVariant2Action? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Braintrust.GetProtectedFieldPolicyResponseRuleVariant2ActionExtensions.ToValueString(value.Value));
            }
        }
    }
}
