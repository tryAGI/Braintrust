
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum PatchProtectedFieldRuleResponseRuleVariant1Stage
    {
        /// <summary>
        ///
        /// </summary>
        Ingest,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchProtectedFieldRuleResponseRuleVariant1StageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchProtectedFieldRuleResponseRuleVariant1Stage value)
        {
            return value switch
            {
                PatchProtectedFieldRuleResponseRuleVariant1Stage.Ingest => "ingest",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchProtectedFieldRuleResponseRuleVariant1Stage? ToEnum(string value)
        {
            return value switch
            {
                "ingest" => PatchProtectedFieldRuleResponseRuleVariant1Stage.Ingest,
                _ => null,
            };
        }
    }
}