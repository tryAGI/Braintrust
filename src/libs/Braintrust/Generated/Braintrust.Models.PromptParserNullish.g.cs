
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PromptParserNullish
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Braintrust.JsonConverters.PromptParserNullishTypeJsonConverter))]
        public global::Braintrust.PromptParserNullishType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("use_cot")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool UseCot { get; set; }

        /// <summary>
        /// Minimum probability for a yes/no answer to count as yes. Only valid when the prompt type is `model_request`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("threshold")]
        public double? Threshold { get; set; }

        /// <summary>
        /// Map of choices to scores (0-1). Used by scorers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("choice_scores")]
        public global::System.Collections.Generic.Dictionary<string, double>? ChoiceScores { get; set; }

        /// <summary>
        /// List of valid choices without score mapping. Used by classifiers that deposit output to tags.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("choice")]
        public global::System.Collections.Generic.IList<string>? Choice { get; set; }

        /// <summary>
        /// If true, adds a 'No match' option. When selected, no tag is deposited.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allow_no_match")]
        public bool? AllowNoMatch { get; set; }

        /// <summary>
        /// If true, adds a 'Skip' option. When selected, the scorer returns null.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allow_skip")]
        public bool? AllowSkip { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PromptParserNullish" /> class.
        /// </summary>
        /// <param name="useCot"></param>
        /// <param name="type"></param>
        /// <param name="threshold">
        /// Minimum probability for a yes/no answer to count as yes. Only valid when the prompt type is `model_request`.
        /// </param>
        /// <param name="choiceScores">
        /// Map of choices to scores (0-1). Used by scorers.
        /// </param>
        /// <param name="choice">
        /// List of valid choices without score mapping. Used by classifiers that deposit output to tags.
        /// </param>
        /// <param name="allowNoMatch">
        /// If true, adds a 'No match' option. When selected, no tag is deposited.
        /// </param>
        /// <param name="allowSkip">
        /// If true, adds a 'Skip' option. When selected, the scorer returns null.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PromptParserNullish(
            bool useCot,
            global::Braintrust.PromptParserNullishType type,
            double? threshold,
            global::System.Collections.Generic.Dictionary<string, double>? choiceScores,
            global::System.Collections.Generic.IList<string>? choice,
            bool? allowNoMatch,
            bool? allowSkip)
        {
            this.Type = type;
            this.UseCot = useCot;
            this.Threshold = threshold;
            this.ChoiceScores = choiceScores;
            this.Choice = choice;
            this.AllowNoMatch = allowNoMatch;
            this.AllowSkip = allowSkip;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PromptParserNullish" /> class.
        /// </summary>
        public PromptParserNullish()
        {
        }

    }
}