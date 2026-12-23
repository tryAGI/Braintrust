
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateProtectedFieldRuleRequestRuleVariant1Action
    {
        /// <summary>
        ///
        /// </summary>
        Redact,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateProtectedFieldRuleRequestRuleVariant1ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateProtectedFieldRuleRequestRuleVariant1Action value)
        {
            return value switch
            {
                CreateProtectedFieldRuleRequestRuleVariant1Action.Redact => "redact",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateProtectedFieldRuleRequestRuleVariant1Action? ToEnum(string value)
        {
            return value switch
            {
                "redact" => CreateProtectedFieldRuleRequestRuleVariant1Action.Redact,
                _ => null,
            };
        }
    }
}