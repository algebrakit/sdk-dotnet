namespace AlgebrakitSDK.Enums;

/// <summary>
/// Represents the type of an interaction.
/// </summary>
public enum InteractionType
{
    MULTISTEP,
    MATH_TABLE,
    FILL_IN_THE_BLANKS,
    GEOMETRY,
    STATISTICS,
    NUMBER_LINE,
    ARITHMETIC,
    CHOICE,
    OPEN_ANSWER,
    MODEL_METHOD,
    MODEL_METHOD_FREEFORM,
    ARITHMETIC_STRATEGIES,

    /// <summary>
    /// This version of the SDK doesn't know the interaction type.
    /// </summary>
    UNKNOWN
}