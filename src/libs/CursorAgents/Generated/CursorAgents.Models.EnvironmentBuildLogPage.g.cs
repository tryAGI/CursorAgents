
#nullable enable

namespace CursorAgents
{
    /// <summary>
    /// One page of a build's install and setup log.
    /// </summary>
    public sealed partial class EnvironmentBuildLogPage
    {
        /// <summary>
        /// Log text after the cursor as whole lines, oldest first, formatted as the dashboard shows it. Command output appears as written, including ANSI color codes. Secret values appear as `[REDACTED]`, and the bodies of Cursor's own install commands as `&lt;system command body hidden&gt;`. Empty when there's nothing new.<br/>
        /// Example: [2026-10-20T14:03:10.002Z] [INSTALL] Command: install - npm ci
        /// </summary>
        /// <example>[2026-10-20T14:03:10.002Z] [INSTALL] Command: install - npm ci</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// Cursor for the next page. Always present, including on the last page.<br/>
        /// Example: eyJzIjoiMTc5MjUwNTAyMTQwMi0wIiwiZCI6IjE3OTI1MDQ5Nzg4NzQtMCJ9
        /// </summary>
        /// <example>eyJzIjoiMTc5MjUwNTAyMTQwMi0wIiwiZCI6IjE3OTI1MDQ5Nzg4NzQtMCJ9</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextCursor")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string NextCursor { get; set; }

        /// <summary>
        /// `true` when the build had finished before the page was read and the page reached the end of its log. While it's `false`, call again with `nextCursor`. A cancelled build counts as finished as soon as its cancellation is requested, so a few more lines can arrive after `complete` is `true`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("complete")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Complete { get; set; }

        /// <summary>
        /// The build's status when the page was read.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::CursorAgents.JsonConverters.EnvironmentBuildLogPageStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::CursorAgents.EnvironmentBuildLogPageStatus Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EnvironmentBuildLogPage" /> class.
        /// </summary>
        /// <param name="text">
        /// Log text after the cursor as whole lines, oldest first, formatted as the dashboard shows it. Command output appears as written, including ANSI color codes. Secret values appear as `[REDACTED]`, and the bodies of Cursor's own install commands as `&lt;system command body hidden&gt;`. Empty when there's nothing new.<br/>
        /// Example: [2026-10-20T14:03:10.002Z] [INSTALL] Command: install - npm ci
        /// </param>
        /// <param name="nextCursor">
        /// Cursor for the next page. Always present, including on the last page.<br/>
        /// Example: eyJzIjoiMTc5MjUwNTAyMTQwMi0wIiwiZCI6IjE3OTI1MDQ5Nzg4NzQtMCJ9
        /// </param>
        /// <param name="complete">
        /// `true` when the build had finished before the page was read and the page reached the end of its log. While it's `false`, call again with `nextCursor`. A cancelled build counts as finished as soon as its cancellation is requested, so a few more lines can arrive after `complete` is `true`.
        /// </param>
        /// <param name="status">
        /// The build's status when the page was read.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EnvironmentBuildLogPage(
            string text,
            string nextCursor,
            bool complete,
            global::CursorAgents.EnvironmentBuildLogPageStatus status)
        {
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
            this.NextCursor = nextCursor ?? throw new global::System.ArgumentNullException(nameof(nextCursor));
            this.Complete = complete;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EnvironmentBuildLogPage" /> class.
        /// </summary>
        public EnvironmentBuildLogPage()
        {
        }

    }
}