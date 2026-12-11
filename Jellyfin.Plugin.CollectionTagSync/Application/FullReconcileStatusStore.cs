using System;

namespace Jellyfin.Plugin.CollectionTagSync.Application;

/// <summary>
/// Retains the current or latest privacy-safe Full Reconcile status.
/// </summary>
public sealed class FullReconcileStatusStore
{
    private static readonly FullReconcileRunResult Idle = new(
        Guid.Empty,
        FullReconcileState.Idle,
        [],
        totalItemCount: 0,
        succeededItemCount: 0,
        failedItemCount: 0);

    private readonly object _sync = new();
    private readonly IPluginConfigurationPersistence? _persistence;
    private FullReconcileRunResult _current = Idle;

    /// <summary>
    /// Initializes a new instance of the <see cref="FullReconcileStatusStore"/> class without persisted state.
    /// </summary>
    public FullReconcileStatusStore()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FullReconcileStatusStore"/> class from persisted diagnostics.
    /// </summary>
    /// <param name="persistence">The active plugin configuration persistence boundary.</param>
    public FullReconcileStatusStore(IPluginConfigurationPersistence persistence)
    {
        ArgumentNullException.ThrowIfNull(persistence);
        _persistence = persistence;
        var paused = persistence.Current.PausedFullReconcile;
        if (paused is null)
        {
            return;
        }

        _current = new FullReconcileRunResult(
            paused.RunId,
            FullReconcileState.AwaitingApproval,
            paused.Reasons ?? [],
            paused.TotalItemCount,
            succeededItemCount: 0,
            failedItemCount: 0);
    }

    /// <summary>
    /// Gets the current immutable status snapshot.
    /// </summary>
    public FullReconcileRunResult Current
    {
        get
        {
            lock (_sync)
            {
                // A configuration save retires the paused plan without starting a new Full Reconcile.
                if (_current.State == FullReconcileState.AwaitingApproval && _persistence is not null)
                {
                    var configuration = _persistence.Current;
                    var paused = configuration.PausedFullReconcile;
                    if (paused is null || paused.RunId != _current.Id || paused.ConfigurationRevision != configuration.Revision)
                    {
                        return Idle;
                    }
                }

                return _current;
            }
        }
    }

    /// <summary>
    /// Replaces the current run snapshot.
    /// </summary>
    /// <param name="status">The immutable replacement snapshot.</param>
    internal void Update(FullReconcileRunResult status)
    {
        ArgumentNullException.ThrowIfNull(status);

        lock (_sync)
        {
            _current = status;
        }
    }
}
