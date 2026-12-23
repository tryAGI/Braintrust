
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum PatchProtectedFieldRuleRequestStage
    {
        /// <summary>
        ///
        /// </summary>
        Ingest,
        /// <summary>
        ///
        /// </summary>
        Read,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchProtectedFieldRuleRequestStageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchProtectedFieldRuleRequestStage value)
        {
            return value switch
            {
                PatchProtectedFieldRuleRequestStage.Ingest => "ingest",
                PatchProtectedFieldRuleRequestStage.Read => "read",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchProtectedFieldRuleRequestStage? ToEnum(string value)
        {
            return value switch
            {
                "ingest" => PatchProtectedFieldRuleRequestStage.Ingest,
                "read" => PatchProtectedFieldRuleRequestStage.Read,
                _ => null,
            };
        }
    }
}