
#nullable enable

namespace CursorAgents
{
    /// <summary>
    /// The build's status when the page was read.
    /// </summary>
    public enum EnvironmentBuildLogPageStatus
    {
        /// <summary>
        ///
        /// </summary>
        Cancelled,
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        InProgress,
        /// <summary>
        ///
        /// </summary>
        Skipped,
        /// <summary>
        ///
        /// </summary>
        Succeeded,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EnvironmentBuildLogPageStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EnvironmentBuildLogPageStatus value)
        {
            return value switch
            {
                EnvironmentBuildLogPageStatus.Cancelled => "CANCELLED",
                EnvironmentBuildLogPageStatus.Failed => "FAILED",
                EnvironmentBuildLogPageStatus.InProgress => "IN_PROGRESS",
                EnvironmentBuildLogPageStatus.Skipped => "SKIPPED",
                EnvironmentBuildLogPageStatus.Succeeded => "SUCCEEDED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EnvironmentBuildLogPageStatus? ToEnum(string value)
        {
            return value switch
            {
                "CANCELLED" => EnvironmentBuildLogPageStatus.Cancelled,
                "FAILED" => EnvironmentBuildLogPageStatus.Failed,
                "IN_PROGRESS" => EnvironmentBuildLogPageStatus.InProgress,
                "SKIPPED" => EnvironmentBuildLogPageStatus.Skipped,
                "SUCCEEDED" => EnvironmentBuildLogPageStatus.Succeeded,
                _ => null,
            };
        }
    }
}