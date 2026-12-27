using System.Text.Json.Serialization;
using AlgebrakitSDK.Enums;
using AlgebrakitSDK.Models.Responses;
using AlgebrakitSDK.Serialization;

namespace AlgebrakitSDK.Models.Shared;

/// <summary>
/// Represents the result of an interaction in the session score.
/// </summary>
public class InteractionResult
{
    /// <summary>
    /// Unique identifier for the interaction.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Type of the interaction.
    /// </summary>
    [JsonPropertyName("type")]
    [JsonConverter(typeof(LenientEnumConverter<InteractionType>))]
    public InteractionType Type { get; set; }

    /// <summary>
    /// Status of the interaction.
    /// </summary>
    [JsonPropertyName("status")]
    [JsonConverter(typeof(LenientEnumConverter<ExerciseStatus>))]
    public ExerciseStatus Status { get; set; }

    /// <summary>
    /// Progress, from 0 to 1. Progress is not the same as marks.
    /// </summary>
    [JsonPropertyName("progress")]
    public double Progress { get; set; }

    /// <summary>
    /// Scoring details, or null if the interaction isn't scored.
    /// </summary>
    [JsonPropertyName("scoring")]
    public InteractionScoring? Scoring { get; set; }

    /// <summary>
    /// Skill tags of the interaction. Empty if <c>WithTags</c> is false in the request.
    /// </summary>
    [JsonPropertyName("tags")]
    public List<FeedbackTag> Tags { get; set; } = new();

    /// <summary>
    /// Events of the interaction, such as evaluations and hints. Empty if <c>WithEvents</c> is false in the request.
    /// </summary>
    [JsonPropertyName("events")]
    public List<InteractionEvent> Events { get; set; } = new();
}

/// <summary>
/// Represents an event of an interaction in the session score.
/// </summary>
public class InteractionEvent
{
    /// <summary>
    /// Timestamp of the event, in milliseconds since the epoch.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public long Timestamp { get; set; }

    /// <summary>
    /// Type of event (EVALUATE, HINT, GIVEUP, SUBMIT).
    /// </summary>
    [JsonPropertyName("event")]
    public string Event { get; set; } = string.Empty;

    /// <summary>
    /// Status of the interaction after the event. Only for evaluations.
    /// </summary>
    [JsonPropertyName("exerciseStatus")]
    [JsonConverter(typeof(LenientEnumConverter<ExerciseStatus>))]
    public ExerciseStatus? ExerciseStatus { get; set; }

    /// <summary>
    /// The engine's result for the student's last input, for example PARSE_ERROR. Only for evaluations.
    /// </summary>
    [JsonPropertyName("inputStatus")]
    [JsonConverter(typeof(LenientEnumConverter<InputStatus>))]
    public InputStatus? InputStatus { get; set; }

    /// <summary>
    /// Progress after the event, from 0 to 1.
    /// </summary>
    [JsonPropertyName("progress")]
    public double? Progress { get; set; }

    /// <summary>
    /// Skill tags of the event.
    /// </summary>
    [JsonPropertyName("tags")]
    public List<FeedbackTag>? Tags { get; set; }

    /// <summary>
    /// Annotations of the event, such as the student's input and the feedback.
    /// </summary>
    [JsonPropertyName("annotations")]
    public List<Annotation>? Annotations { get; set; }

    /// <summary>
    /// Ids of the skills that are probably needed to finish the derivation.
    /// </summary>
    [JsonPropertyName("skillsTodo")]
    public List<string>? SkillsTodo { get; set; }
}
