
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum PatchProtectedFieldRuleResponseRuleVariant2Action
    {
        /// <summary>
        ///
        /// </summary>
        Hide,
        /// <summary>
        ///
        /// </summary>
        Redact,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchProtectedFieldRuleResponseRuleVariant2ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchProtectedFieldRuleResponseRuleVariant2Action value)
        {
            return value switch
            {
                PatchProtectedFieldRuleResponseRuleVariant2Action.Hide => "hide",
                PatchProtectedFieldRuleResponseRuleVariant2Action.Redact => "redact",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchProtectedFieldRuleResponseRuleVariant2Action? ToEnum(string value)
        {
            return value switch
            {
                "hide" => PatchProtectedFieldRuleResponseRuleVariant2Action.Hide,
                "redact" => PatchProtectedFieldRuleResponseRuleVariant2Action.Redact,
                _ => null,
            };
        }
    }
}