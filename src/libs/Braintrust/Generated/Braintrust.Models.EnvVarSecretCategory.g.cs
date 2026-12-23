
#nullable enable

namespace Braintrust
{
    /// <summary>
    /// The category of the secret
    /// </summary>
    public enum EnvVarSecretCategory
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
    public static class EnvVarSecretCategoryExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EnvVarSecretCategory value)
        {
            return value switch
            {
                EnvVarSecretCategory.AiProvider => "ai_provider",
                EnvVarSecretCategory.AutomationIntegration => "automation_integration",
                EnvVarSecretCategory.EnvVar => "env_var",
                EnvVarSecretCategory.SandboxProvider => "sandbox_provider",
                EnvVarSecretCategory.WorldService => "world_service",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EnvVarSecretCategory? ToEnum(string value)
        {
            return value switch
            {
                "ai_provider" => EnvVarSecretCategory.AiProvider,
                "automation_integration" => EnvVarSecretCategory.AutomationIntegration,
                "env_var" => EnvVarSecretCategory.EnvVar,
                "sandbox_provider" => EnvVarSecretCategory.SandboxProvider,
                "world_service" => EnvVarSecretCategory.WorldService,
                _ => null,
            };
        }
    }
}