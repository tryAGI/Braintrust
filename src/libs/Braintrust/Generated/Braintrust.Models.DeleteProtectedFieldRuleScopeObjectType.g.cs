
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// Policy scope: 'organization' (applies to every project in the organization) or 'project'.
    /// </summary>
    public enum DeleteProtectedFieldRuleScopeObjectType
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
    public static class DeleteProtectedFieldRuleScopeObjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeleteProtectedFieldRuleScopeObjectType value)
        {
            return value switch
            {
                DeleteProtectedFieldRuleScopeObjectType.Organization => "organization",
                DeleteProtectedFieldRuleScopeObjectType.Project => "project",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeleteProtectedFieldRuleScopeObjectType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => DeleteProtectedFieldRuleScopeObjectType.Organization,
                "project" => DeleteProtectedFieldRuleScopeObjectType.Project,
                _ => null,
            };
        }
    }
}