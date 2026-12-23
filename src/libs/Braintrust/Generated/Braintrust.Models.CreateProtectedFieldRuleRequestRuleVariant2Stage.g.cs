
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateProtectedFieldRuleRequestRuleVariant2Stage
    {
        /// <summary>
        ///
        /// </summary>
        Read,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateProtectedFieldRuleRequestRuleVariant2StageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateProtectedFieldRuleRequestRuleVariant2Stage value)
        {
            return value switch
            {
                CreateProtectedFieldRuleRequestRuleVariant2Stage.Read => "read",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateProtectedFieldRuleRequestRuleVariant2Stage? ToEnum(string value)
        {
            return value switch
            {
                "read" => CreateProtectedFieldRuleRequestRuleVariant2Stage.Read,
                _ => null,
            };
        }
    }
}