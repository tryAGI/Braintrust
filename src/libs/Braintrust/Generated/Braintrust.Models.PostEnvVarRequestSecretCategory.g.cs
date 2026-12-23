
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// The category of the secret<br/>
    /// Default Value: env_var
    /// </summary>
    public enum PostEnvVarRequestSecretCategory
    {
        /// <summary>
        ///
        /// </summary>
        AiProvider,
        /// <summary>
        ///
        /// </summary>
        AutomationIntegration,
        /// <summary>
        ///
        /// </summary>
        EnvVar,
        /// <summary>
        ///
        /// </summary>
        SandboxProvider,
        /// <summary>
        ///
        /// </summary>
        WorldService,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PostEnvVarRequestSecretCategoryExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PostEnvVarRequestSecretCategory value)
        {
            return value switch
            {
                PostEnvVarRequestSecretCategory.AiProvider => "ai_provider",
                PostEnvVarRequestSecretCategory.AutomationIntegration => "automation_integration",
                PostEnvVarRequestSecretCategory.EnvVar => "env_var",
                PostEnvVarRequestSecretCategory.SandboxProvider => "sandbox_provider",
                PostEnvVarRequestSecretCategory.WorldService => "world_service",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PostEnvVarRequestSecretCategory? ToEnum(string value)
        {
            return value switch
            {
                "ai_provider" => PostEnvVarRequestSecretCategory.AiProvider,
                "automation_integration" => PostEnvVarRequestSecretCategory.AutomationIntegration,
                "env_var" => PostEnvVarRequestSecretCategory.EnvVar,
                "sandbox_provider" => PostEnvVarRequestSecretCategory.SandboxProvider,
                "world_service" => PostEnvVarRequestSecretCategory.WorldService,
                _ => null,
            };
        }
    }
}