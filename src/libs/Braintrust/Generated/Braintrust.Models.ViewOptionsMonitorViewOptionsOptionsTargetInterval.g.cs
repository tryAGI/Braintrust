
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum ViewOptionsMonitorViewOptionsOptionsTargetInterval
    {
        /// <summary>
        ///
        /// </summary>
        Day,
        /// <summary>
        ///
        /// </summary>
        Week,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ViewOptionsMonitorViewOptionsOptionsTargetIntervalExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ViewOptionsMonitorViewOptionsOptionsTargetInterval value)
        {
            return value switch
            {
                ViewOptionsMonitorViewOptionsOptionsTargetInterval.Day => "day",
                ViewOptionsMonitorViewOptionsOptionsTargetInterval.Week => "week",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ViewOptionsMonitorViewOptionsOptionsTargetInterval? ToEnum(string value)
        {
            return value switch
            {
                "day" => ViewOptionsMonitorViewOptionsOptionsTargetInterval.Day,
                "week" => ViewOptionsMonitorViewOptionsOptionsTargetInterval.Week,
                _ => null,
            };
        }
    }
}