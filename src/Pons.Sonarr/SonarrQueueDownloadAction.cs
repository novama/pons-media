namespace Pons.Sonarr;

/// <summary>The action to take in the download client when removing a tracked queue entry.</summary>
public enum SonarrQueueDownloadAction
{
    /// <summary>Remove the download and its data from the download client.</summary>
    RemoveWithData = 1,

    /// <summary>Move the download to the client's post-import category.</summary>
    ChangeCategory = 2,

    /// <summary>Leave the download in the client.</summary>
    LeaveInClient = 3,
}
