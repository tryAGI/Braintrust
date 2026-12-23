
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// Policy scope: 'organization' (applies to every project in the organization) or 'project'.
    /// </summary>
    public enum GetProtectedFieldPolicyScopeObjectType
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
    public static class GetProtectedFieldPolicyScopeObjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetProtectedFieldPolicyScopeObjectType value)
        {
            return value switch
            {
                GetProtectedFieldPolicyScopeObjectType.Organization => "organization",
                GetProtectedFieldPolicyScopeObjectType.Project => "project",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetProtectedFieldPolicyScopeObjectType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => GetProtectedFieldPolicyScopeObjectType.Organization,
                "project" => GetProtectedFieldPolicyScopeObjectType.Project,
                _ => null,
            };
        }
    }
}