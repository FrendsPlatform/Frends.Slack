using System.ComponentModel;

namespace Frends.Slack.ListChannels.Definitions;

/// <summary>
/// Essential parameters.
/// </summary>
public class Input
{
    /// <summary>
    /// Number of channels to return.
    /// </summary>
    /// <example>100</example>
    [DefaultValue(100)]
    public int Limit { get; set; } = 100;

    /// <summary>
    /// A pagination cursor used to continue listing channels from where the previous ListChannels task execution stopped.
    /// Set this to the NextCursor value returned in the previous result to fetch the next batch of channels.
    /// </summary>
    /// <example>e3VzZXI6...</example>
    public string Cursor { get; set; }
}
