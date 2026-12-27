using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AlgebrakitSDK.Models.Shared;

/// <summary>
/// Represents an annotation in session score responses (maintains backward compatibility).
/// Used for /session/score endpoint.
/// </summary>
public class Annotation
{
    /// <summary>
    /// Type of annotation (HINT, ERROR_FEEDBACK, INPUT_EXPRESSION, SELECTED_OPTIONS, NEXT_STEP).
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Expression content (array of rich content).
    /// </summary>
    [JsonPropertyName("expr")]
    public List<RichContent>? Expr { get; set; }

    /// <summary>
    /// Main content (array of rich content).
    /// </summary>
    [JsonPropertyName("main")]
    public List<RichContent>? Main { get; set; }

    /// <summary>
    /// Sub content (array of rich content).
    /// </summary>
    [JsonPropertyName("sub")]
    public List<RichContent>? Sub { get; set; }

    /// <summary>
    /// The selected options, for SELECTED_OPTIONS annotations: letters separated by commas, for example <c>A,C</c>.
    /// </summary>
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    /// <summary>
    /// Index of the gap in a Fill in the Blanks question, starting from 1.
    /// </summary>
    [JsonPropertyName("gapIndex")]
    public int? GapIndex { get; set; }

    /// <summary>
    /// Row index in a Math Table question, starting from 1.
    /// </summary>
    [JsonPropertyName("row")]
    public int? Row { get; set; }

    /// <summary>
    /// Column index in a Math Table question, starting from 1.
    /// </summary>
    [JsonPropertyName("col")]
    public int? Col { get; set; }

    /// <summary>
    /// True for input in the answer field of an Arithmetic Notebook. Null for other inputs.
    /// </summary>
    [JsonPropertyName("answer")]
    public bool? Answer { get; set; }
}

/// <summary>
/// Represents rich content with MIME type information.
/// </summary>
public class RichContent
{
    /// <summary>
    /// The content string.
    /// </summary>
    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// MIME type of the content.
    /// </summary>
    [JsonPropertyName("mimeType")]
    public string MimeType { get; set; } = string.Empty;

    /// <summary>
    /// Additional Algebrakit-specific information.
    /// </summary>
    [JsonPropertyName("akit")]
    public string? Akit { get; set; }
}