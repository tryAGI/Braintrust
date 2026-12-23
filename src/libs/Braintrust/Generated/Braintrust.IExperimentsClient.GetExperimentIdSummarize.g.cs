#nullable enable

namespace Braintrust
{
    public partial interface IExperimentsClient
    {
        /// <summary>
        /// Summarize experiment<br/>
        /// Return the experiment and project names and URLs. Set `summarize_scores=true` to include aggregate scores and metrics, with differences, improvements, and regressions relative to a comparison experiment. Use `comparison_experiment_id` to select the comparison; otherwise, the experiment's base experiment or the most recent experiment in the project is used.
        /// </summary>
        /// <param name="experimentId">
        /// Experiment id
        /// </param>
        /// <param name="summarizeScores">
        /// Whether to summarize the scores and metrics. If false (or omitted), only the metadata will be returned.
        /// </param>
        /// <param name="comparisonExperimentId">
        /// The experiment to compare against, if summarizing scores and metrics. If omitted, will fall back to the `base_exp_id` stored in the experiment metadata, and then to the most recent experiment run in the same project. Must pass `summarize_scores=true` for this id to be used
        /// </param>
        /// <param name="includeConfidenceIntervals">
        /// Whether to include standard_error and 95% confidence_interval on score and metric summaries (opt-in for SDK backward compatibility).
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Braintrust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.SummarizeExperimentResponse> GetExperimentIdSummarizeAsync(
            global::System.Guid experimentId,
            bool? summarizeScores = default,
            global::System.Guid? comparisonExperimentId = default,
            bool? includeConfidenceIntervals = default,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Summarize experiment<br/>
        /// Return the experiment and project names and URLs. Set `summarize_scores=true` to include aggregate scores and metrics, with differences, improvements, and regressions relative to a comparison experiment. Use `comparison_experiment_id` to select the comparison; otherwise, the experiment's base experiment or the most recent experiment in the project is used.
        /// </summary>
        /// <param name="experimentId">
        /// Experiment id
        /// </param>
        /// <param name="summarizeScores">
        /// Whether to summarize the scores and metrics. If false (or omitted), only the metadata will be returned.
        /// </param>
        /// <param name="comparisonExperimentId">
        /// The experiment to compare against, if summarizing scores and metrics. If omitted, will fall back to the `base_exp_id` stored in the experiment metadata, and then to the most recent experiment run in the same project. Must pass `summarize_scores=true` for this id to be used
        /// </param>
        /// <param name="includeConfidenceIntervals">
        /// Whether to include standard_error and 95% confidence_interval on score and metric summaries (opt-in for SDK backward compatibility).
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Braintrust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Braintrust.AutoSDKHttpResponse<global::Braintrust.SummarizeExperimentResponse>> GetExperimentIdSummarizeAsResponseAsync(
            global::System.Guid experimentId,
            bool? summarizeScores = default,
            global::System.Guid? comparisonExperimentId = default,
            bool? includeConfidenceIntervals = default,
            global::Braintrust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}