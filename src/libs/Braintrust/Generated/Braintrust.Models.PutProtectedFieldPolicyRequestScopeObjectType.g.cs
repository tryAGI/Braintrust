
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// Policy scope: 'organization' (applies to every project in the organization) or 'project'.
    /// </summary>
    public enum PutProtectedFieldPolicyRequestScopeObjectType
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
    public static class PutProtectedFieldPolicyRequestScopeObjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutProtectedFieldPolicyRequestScopeObjectType value)
        {
            return value switch
            {
                PutProtectedFieldPolicyRequestScopeObjectType.Organization => "organization",
                PutProtectedFieldPolicyRequestScopeObjectType.Project => "project",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutProtectedFieldPolicyRequestScopeObjectType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => PutProtectedFieldPolicyRequestScopeObjectType.Organization,
                "project" => PutProtectedFieldPolicyRequestScopeObjectType.Project,
                _ => null,
            };
        }
    }
}