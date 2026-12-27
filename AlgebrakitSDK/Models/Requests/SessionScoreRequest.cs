using System.Text.Json.Serialization;

namespace AlgebrakitSDK.Models.Requests;

/// <summary>
/// Represents a request to retrieve session scores.
/// </summary>
public class SessionScoreRequest
{
    /// <summary>
    /// Unique identifier for the session to score.
    /// </summary>
    [JsonPropertyName("sessionId")]
    public string SessionId { get; set; } = string.Empty;

    /// <summary>
    /// Indicates if the session should be locked to prevent future changes.
    /// </summary>
    [JsonPropertyName("lockSession")]
    public bool LockSession { get; set; } = false;

    /// <summary>
    /// Include the events (evaluations, hints, etc.) of each interaction. Default: true.
    /// </summary>
    [JsonPropertyName("withEvents")]
    public bool? WithEvents { get; set; }

    /// <summary>
    /// Include the annotations of each event, such as the student's input and the feedback. Default: true.
    /// </summary>
    [JsonPropertyName("withEventAnnotations")]
    public bool? WithEventAnnotations { get; set; }

    /// <summary>
    /// Include skill tags. Default: true.
    /// </summary>
    [JsonPropertyName("withTags")]
    public bool? WithTags { get; set; }

    /// <summary>
    /// Include descriptions of the skill tags. Defaults to the value of <see cref="WithTags"/>.
    /// </summary>
    [JsonPropertyName("withTagDescriptions")]
    public bool? WithTagDescriptions { get; set; }
}