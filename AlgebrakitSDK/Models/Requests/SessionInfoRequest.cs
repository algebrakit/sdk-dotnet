using System.Text.Json.Serialization;

namespace AlgebrakitSDK.Models.Requests;

/// <summary>
/// Represents a request to retrieve session information.
/// </summary>
public class SessionInfoRequest
{
    /// <summary>
    /// Unique identifier for the session to retrieve information for.
    /// </summary>
    [JsonPropertyName("sessionId")]
    public string SessionId { get; set; } = string.Empty;

    /// <summary>
    /// Include the worked solution of each interaction, step by step. Default: true.
    /// </summary>
    [JsonPropertyName("withDerivations")]
    public bool? WithDerivations { get; set; }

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

    /// <summary>
    /// Include the scoring. Default: true.
    /// </summary>
    [JsonPropertyName("withScoring")]
    public bool? WithScoring { get; set; }

    /// <summary>
    /// Translate the skill tags with a skill mapping defined for your account: its name, optionally with a version,
    /// for example <c>skill-map</c> or <c>skill-map.v3</c>. Can't be combined with <see cref="SkillTaxonomyVersion"/>.
    /// </summary>
    [JsonPropertyName("skillMapping")]
    public string? SkillMapping { get; set; }

    /// <summary>
    /// Return the skill tags in this major version of the Algebrakit skill taxonomy, for example
    /// <c>akit.skill-taxonomy.v1</c>. Can't be combined with <see cref="SkillMapping"/>.
    /// </summary>
    [JsonPropertyName("skillTaxonomyVersion")]
    public string? SkillTaxonomyVersion { get; set; }
}