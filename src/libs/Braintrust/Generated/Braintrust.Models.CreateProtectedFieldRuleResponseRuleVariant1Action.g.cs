
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateProtectedFieldRuleResponseRuleVariant1Action
    {
        /// <summary>
        ///
        /// </summary>
        Redact,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateProtectedFieldRuleResponseRuleVariant1ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateProtectedFieldRuleResponseRuleVariant1Action value)
        {
            return value switch
            {
                CreateProtectedFieldRuleResponseRuleVariant1Action.Redact => "redact",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateProtectedFieldRuleResponseRuleVariant1Action? ToEnum(string value)
        {
            return value switch
            {
                "redact" => CreateProtectedFieldRuleResponseRuleVariant1Action.Redact,
                _ => null,
            };
        }
    }
}