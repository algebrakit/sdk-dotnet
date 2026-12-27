namespace AlgebrakitSDK.Enums;

/// <summary>
/// The engine's result for a single input. More detailed than <see cref="ExerciseStatus"/>, which is the
/// status of the whole interaction.
/// </summary>
public enum InputStatus
{
    FINISHED,
    CORRECT,
    MISSING_STEP,
    UNKNOWN_STEP,
    USER_DEFINITION,
    TRUE_EXPRESSION,
    FALSE_EXPRESSION,
    ERROR,
    NO_MATCH,
    PARSE_ERROR,
    STRATEGY_ERROR,
    ASSESSMENT_SUBMITTED,
    REDACTED,

    /// <summary>
    /// The result is unknown, or this version of the SDK doesn't know the value.
    /// </summary>
    UNKNOWN
}
