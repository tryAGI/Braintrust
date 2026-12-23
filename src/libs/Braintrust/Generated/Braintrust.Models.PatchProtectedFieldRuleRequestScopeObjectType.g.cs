
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// Policy scope: 'organization' (applies to every project in the organization) or 'project'.
    /// </summary>
    public enum PatchProtectedFieldRuleRequestScopeObjectType
    {
        /// <summary>
        /// 'organization' (applies to every project in the organization) or 'project'.
        /// </summary>
        Organization,
        /// <summary>
        /// 'organization' (applies to every project in the organization) or 'project'.
        /// </summary>
        Project,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchProtectedFieldRuleRequestScopeObjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchProtectedFieldRuleRequestScopeObjectType value)
        {
            return value switch
            {
                PatchProtectedFieldRuleRequestScopeObjectType.Organization => "organization",
                PatchProtectedFieldRuleRequestScopeObjectType.Project => "project",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchProtectedFieldRuleRequestScopeObjectType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => PatchProtectedFieldRuleRequestScopeObjectType.Organization,
                "project" => PatchProtectedFieldRuleRequestScopeObjectType.Project,
                _ => null,
            };
        }
    }
}