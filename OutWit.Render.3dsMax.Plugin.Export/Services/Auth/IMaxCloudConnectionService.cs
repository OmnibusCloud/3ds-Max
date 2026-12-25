using OutWit.Cloud.SDK;

namespace OutWit.Render.ThreeDsMax.Plugin.Export.Services.Auth;

/// <summary>
/// Owns the authenticated OmnibusCloud client connection for the plugin session.
/// </summary>
public interface IMaxCloudConnectionService : IAsyncDisposable
{
    /// <summary>
    /// Returns a connected authenticated client for the given server URL, or null when
    /// no signed-in session is available or the connection cannot be established.
    /// </summary>
    /// <param name="serverUrl">The OmnibusCloud engine base URL.</param>
    /// <param name="cancellationToken">Cancels the connection attempt.</param>
    /// <returns>The connected client, or null.</returns>
    Task<IWitCloudClient?> GetClientAsync(string serverUrl, CancellationToken cancellationToken = default);

    /// <summary>
    /// Why the last <see cref="GetClientAsync"/> brought no client although somebody is signed in, in the words of
    /// the SDK: a server that has to be updated, one that does not answer. Null when it brought one, or when
    /// nobody is signed in.
    /// </summary>
    string? LastFailure { get; }
}
