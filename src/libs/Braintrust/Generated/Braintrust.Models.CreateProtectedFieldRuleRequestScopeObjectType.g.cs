
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// Policy scope: 'organization' (applies to every project in the organization) or 'project'.
    /// </summary>
    public enum CreateProtectedFieldRuleRequestScopeObjectType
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
    public static class CreateProtectedFieldRuleRequestScopeObjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateProtectedFieldRuleRequestScopeObjectType value)
        {
            return value switch
            {
                CreateProtectedFieldRuleRequestScopeObjectType.Organization => "organization",
                CreateProtectedFieldRuleRequestScopeObjectType.Project => "project",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateProtectedFieldRuleRequestScopeObjectType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => CreateProtectedFieldRuleRequestScopeObjectType.Organization,
                "project" => CreateProtectedFieldRuleRequestScopeObjectType.Project,
                _ => null,
            };
        }
    }
}