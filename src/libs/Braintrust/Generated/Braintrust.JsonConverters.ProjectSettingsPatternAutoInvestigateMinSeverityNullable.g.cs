#nullable enable

namespace Braintrust.JsonConverters
{
    /// <inheritdoc />
    public sealed class ProjectSettingsPatternAutoInvestigateMinSeverityNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Braintrust.ProjectSettingsPatternAutoInvestigateMinSeverity?>
    {
        /// <inheritdoc />
        public override global::Braintrust.ProjectSettingsPatternAutoInvestigateMinSeverity? Read(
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
                        return global::Braintrust.ProjectSettingsPatternAutoInvestigateMinSeverityExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Braintrust.ProjectSettingsPatternAutoInvestigateMinSeverity)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Braintrust.ProjectSettingsPatternAutoInvestigateMinSeverity?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Braintrust.ProjectSettingsPatternAutoInvestigateMinSeverity? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Braintrust.ProjectSettingsPatternAutoInvestigateMinSeverityExtensions.ToValueString(value.Value));
            }
        }
    }
}
