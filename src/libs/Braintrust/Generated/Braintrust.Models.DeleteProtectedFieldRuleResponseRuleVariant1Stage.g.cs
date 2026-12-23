
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum DeleteProtectedFieldRuleResponseRuleVariant1Stage
    {
        /// <summary>
        ///
        /// </summary>
        Ingest,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DeleteProtectedFieldRuleResponseRuleVariant1StageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeleteProtectedFieldRuleResponseRuleVariant1Stage value)
        {
            return value switch
            {
                DeleteProtectedFieldRuleResponseRuleVariant1Stage.Ingest => "ingest",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeleteProtectedFieldRuleResponseRuleVariant1Stage? ToEnum(string value)
        {
            return value switch
            {
                "ingest" => DeleteProtectedFieldRuleResponseRuleVariant1Stage.Ingest,
                _ => null,
            };
        }
    }
}