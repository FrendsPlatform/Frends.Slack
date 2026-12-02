using System.Collections.Generic;

namespace Frends.Slack.GetChannelMessages.Definitions;

/// <summary>
/// Result of the task.
/// </summary>
public class Result
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Result"/> class.
    /// </summary>
    /// <param name="success">Indicates whether the operation was successful.</param>
    /// <param name="error">Details of the error, if the operation failed.</param>
    internal Result(bool success = true, Error error = null)
    {
        Success = success;
        Error = error;
    }

    /// <summary>
    /// Indicates if the task completed successfully.
    /// </summary>
    /// <example>true</example>
    public bool Success { get; set; }

    /// <summary>
    /// List of messages retrieved from the channel
    /// </summary>
    /// <example>[ { Text = "Hello world!", Ts = 7/31/2025 10:04:07 AM, User = "U12345678" } ]</example>
    public List<SlackMessage> Messages { get; set; }

    /// <summary>
    /// Whether more messages are available for pagination
    /// </summary>
    /// <example>true</example>
    public bool HasMore { get; set; }

    /// <summary>
    /// Error that occurred during task execution.
    /// </summary>
    /// <example>object { string Message, object { Exception Exception } AdditionalInfo }</example>
    public Error Error { get; set; }
}
