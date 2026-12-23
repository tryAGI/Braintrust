
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum PatchProtectedFieldRuleResponseRuleVariant1Action
    {
        /// <summary>
        ///
        /// </summary>
        Redact,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchProtectedFieldRuleResponseRuleVariant1ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchProtectedFieldRuleResponseRuleVariant1Action value)
        {
            return value switch
            {
                PatchProtectedFieldRuleResponseRuleVariant1Action.Redact => "redact",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchProtectedFieldRuleResponseRuleVariant1Action? ToEnum(string value)
        {
            return value switch
            {
                "redact" => PatchProtectedFieldRuleResponseRuleVariant1Action.Redact,
                _ => null,
            };
        }
    }
}