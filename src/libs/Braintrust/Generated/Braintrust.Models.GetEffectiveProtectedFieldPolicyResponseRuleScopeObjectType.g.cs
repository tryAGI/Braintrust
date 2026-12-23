
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// The object type that the ACL applies to
    /// </summary>
    public enum GetEffectiveProtectedFieldPolicyResponseRuleScopeObjectType
    {
        /// <summary>
        ///
        /// </summary>
        Organization,
        /// <summary>
        ///
        /// </summary>
        Project,
        /// <summary>
        ///
        /// </summary>
        ProjectGroupProjects,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetEffectiveProtectedFieldPolicyResponseRuleScopeObjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetEffectiveProtectedFieldPolicyResponseRuleScopeObjectType value)
        {
            return value switch
            {
                GetEffectiveProtectedFieldPolicyResponseRuleScopeObjectType.Organization => "organization",
                GetEffectiveProtectedFieldPolicyResponseRuleScopeObjectType.Project => "project",
                GetEffectiveProtectedFieldPolicyResponseRuleScopeObjectType.ProjectGroupProjects => "project_group_projects",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetEffectiveProtectedFieldPolicyResponseRuleScopeObjectType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => GetEffectiveProtectedFieldPolicyResponseRuleScopeObjectType.Organization,
                "project" => GetEffectiveProtectedFieldPolicyResponseRuleScopeObjectType.Project,
                "project_group_projects" => GetEffectiveProtectedFieldPolicyResponseRuleScopeObjectType.ProjectGroupProjects,
                _ => null,
            };
        }
    }
}