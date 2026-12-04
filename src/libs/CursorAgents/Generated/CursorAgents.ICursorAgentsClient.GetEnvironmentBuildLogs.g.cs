#nullable enable

namespace CursorAgents
{
    public partial interface ICursorAgentsClient
    {
        /// <summary>
        /// Get environment build logs<br/>
        /// Read the install and setup log the dashboard shows for a build. Call it without `cursor` for the first page, then pass each response's `nextCursor` back until `complete` is `true`. A page never waits for new output. On a running build, it holds what the build has written so far, which can be nothing, so call again with the last `nextCursor` every few seconds to follow the build. Each page reads up to 2,000 entries, and about 2 MiB, from each of the two streams a build logs to, its Docker image build and its clone, install, and setup output. Cursor cuts an entry longer than 1,024 characters, or 8,192 in the Docker image build, when it writes the entry, and ends it with ` [truncated]`. Access follows GET /v1/environments/{id}/builds/{buildId}, except in two cases that return `403 repository_access`. On a team environment, a member whose connected source control account can't access all of the environment's current repositories gets it; team admins and team service account API keys don't need that access, and a user-scoped token gets the check of the member it acts for. An API key limited to certain repositories, or a user-scoped token it minted, gets it when a repository the build ran is outside that limit (such as one the environment has since dropped, or one the build checked out that its saved configuration doesn't name), when the build ran no repository, when its saved configuration can't be read, or when a finished build saved no configuration and recorded no checkout. While a running build has saved neither yet, as in its first moments, such a key gets empty pages instead. An environment that doesn't exist or isn't visible to the API key returns `404 environment_not_found`, and a build ID that isn't one of the environment's builds returns `404 build_not_found`. Cursor keeps a build's log for 10 days after its last line, and keeps about the last 10,000 entries of each stream. After 10 days, the first page has empty `text`, and `complete` is `true`.
        /// </summary>
        /// <param name="id">
        /// Example: 8f14e45f-ceea-4e6b-9c3a-1d2e3f4a5b6c
        /// </param>
        /// <param name="buildId">
        /// Unique build identifier, in the form `bld-YYYYMMDD-&lt;uuid&gt;`.<br/>
        /// Example: bld-20260930-3c59dc04-8a1d-4b6e-9f2a-7e5d1c0b9a8f
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::CursorAgents.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::CursorAgents.EnvironmentBuildLogPage> GetEnvironmentBuildLogsAsync(
            global::System.Guid id,
            string buildId,
            string? cursor = default,
            global::CursorAgents.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get environment build logs<br/>
        /// Read the install and setup log the dashboard shows for a build. Call it without `cursor` for the first page, then pass each response's `nextCursor` back until `complete` is `true`. A page never waits for new output. On a running build, it holds what the build has written so far, which can be nothing, so call again with the last `nextCursor` every few seconds to follow the build. Each page reads up to 2,000 entries, and about 2 MiB, from each of the two streams a build logs to, its Docker image build and its clone, install, and setup output. Cursor cuts an entry longer than 1,024 characters, or 8,192 in the Docker image build, when it writes the entry, and ends it with ` [truncated]`. Access follows GET /v1/environments/{id}/builds/{buildId}, except in two cases that return `403 repository_access`. On a team environment, a member whose connected source control account can't access all of the environment's current repositories gets it; team admins and team service account API keys don't need that access, and a user-scoped token gets the check of the member it acts for. An API key limited to certain repositories, or a user-scoped token it minted, gets it when a repository the build ran is outside that limit (such as one the environment has since dropped, or one the build checked out that its saved configuration doesn't name), when the build ran no repository, when its saved configuration can't be read, or when a finished build saved no configuration and recorded no checkout. While a running build has saved neither yet, as in its first moments, such a key gets empty pages instead. An environment that doesn't exist or isn't visible to the API key returns `404 environment_not_found`, and a build ID that isn't one of the environment's builds returns `404 build_not_found`. Cursor keeps a build's log for 10 days after its last line, and keeps about the last 10,000 entries of each stream. After 10 days, the first page has empty `text`, and `complete` is `true`.
        /// </summary>
        /// <param name="id">
        /// Example: 8f14e45f-ceea-4e6b-9c3a-1d2e3f4a5b6c
        /// </param>
        /// <param name="buildId">
        /// Unique build identifier, in the form `bld-YYYYMMDD-&lt;uuid&gt;`.<br/>
        /// Example: bld-20260930-3c59dc04-8a1d-4b6e-9f2a-7e5d1c0b9a8f
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::CursorAgents.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::CursorAgents.AutoSDKHttpResponse<global::CursorAgents.EnvironmentBuildLogPage>> GetEnvironmentBuildLogsAsResponseAsync(
            global::System.Guid id,
            string buildId,
            string? cursor = default,
            global::CursorAgents.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}