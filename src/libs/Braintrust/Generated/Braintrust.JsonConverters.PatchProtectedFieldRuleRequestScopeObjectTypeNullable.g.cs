#nullable enable

namespace Braintrust.JsonConverters
{
    /// <inheritdoc />
    public sealed class PatchProtectedFieldRuleRequestScopeObjectTypeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Braintrust.PatchProtectedFieldRuleRequestScopeObjectType?>
    {
        /// <inheritdoc />
        public override global::Braintrust.PatchProtectedFieldRuleRequestScopeObjectType? Read(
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
                        return global::Braintrust.PatchProtectedFieldRuleRequestScopeObjectTypeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Braintrust.PatchProtectedFieldRuleRequestScopeObjectType)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Braintrust.PatchProtectedFieldRuleRequestScopeObjectType?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Braintrust.PatchProtectedFieldRuleRequestScopeObjectType? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Braintrust.PatchProtectedFieldRuleRequestScopeObjectTypeExtensions.ToValueString(value.Value));
            }
        }
    }
}
