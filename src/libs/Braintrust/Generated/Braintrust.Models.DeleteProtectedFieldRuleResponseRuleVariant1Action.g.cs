
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum DeleteProtectedFieldRuleResponseRuleVariant1Action
    {
        /// <summary>
        ///
        /// </summary>
        Redact,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DeleteProtectedFieldRuleResponseRuleVariant1ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeleteProtectedFieldRuleResponseRuleVariant1Action value)
        {
            return value switch
            {
                DeleteProtectedFieldRuleResponseRuleVariant1Action.Redact => "redact",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeleteProtectedFieldRuleResponseRuleVariant1Action? ToEnum(string value)
        {
            return value switch
            {
                "redact" => DeleteProtectedFieldRuleResponseRuleVariant1Action.Redact,
                _ => null,
            };
        }
    }
}