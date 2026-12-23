
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum DeleteProtectedFieldRuleResponseRuleVariant2Stage
    {
        /// <summary>
        ///
        /// </summary>
        Read,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DeleteProtectedFieldRuleResponseRuleVariant2StageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeleteProtectedFieldRuleResponseRuleVariant2Stage value)
        {
            return value switch
            {
                DeleteProtectedFieldRuleResponseRuleVariant2Stage.Read => "read",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeleteProtectedFieldRuleResponseRuleVariant2Stage? ToEnum(string value)
        {
            return value switch
            {
                "read" => DeleteProtectedFieldRuleResponseRuleVariant2Stage.Read,
                _ => null,
            };
        }
    }
}