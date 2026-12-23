
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateProtectedFieldRuleResponseRuleVariant2Action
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
    public static class CreateProtectedFieldRuleResponseRuleVariant2ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateProtectedFieldRuleResponseRuleVariant2Action value)
        {
            return value switch
            {
                CreateProtectedFieldRuleResponseRuleVariant2Action.Hide => "hide",
                CreateProtectedFieldRuleResponseRuleVariant2Action.Redact => "redact",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateProtectedFieldRuleResponseRuleVariant2Action? ToEnum(string value)
        {
            return value switch
            {
                "hide" => CreateProtectedFieldRuleResponseRuleVariant2Action.Hide,
                "redact" => CreateProtectedFieldRuleResponseRuleVariant2Action.Redact,
                _ => null,
            };
        }
    }
}