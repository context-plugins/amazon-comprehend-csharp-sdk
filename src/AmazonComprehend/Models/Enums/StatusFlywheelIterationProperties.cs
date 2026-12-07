using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

/// <summary>
/// The status of the flywheel iteration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusFlywheelIterationProperties>))]
public sealed class StatusFlywheelIterationProperties : OpenStringEnum<StatusFlywheelIterationProperties>
{
    private StatusFlywheelIterationProperties(string value) : base(value)
    {
    }

    public static readonly StatusFlywheelIterationProperties Training = new("TRAINING");

    public static readonly StatusFlywheelIterationProperties Evaluating = new("EVALUATING");

    public static readonly StatusFlywheelIterationProperties Completed = new("COMPLETED");

    public static readonly StatusFlywheelIterationProperties Failed = new("FAILED");

    public static readonly StatusFlywheelIterationProperties StopRequested = new("STOP_REQUESTED");

    public static readonly StatusFlywheelIterationProperties Stopped = new("STOPPED");

    public TResult Match<TResult>(Func<TResult> onTraining,
        Func<TResult> onEvaluating,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onStopRequested,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Training => onTraining(),
            _ when this == Evaluating => onEvaluating(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == StopRequested => onStopRequested(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onTraining,
        Action onEvaluating,
        Action onCompleted,
        Action onFailed,
        Action onStopRequested,
        Action onStopped,
        Action<string> otherwise)
    {
        if (this == Training) onTraining();
        else if (this == Evaluating) onEvaluating();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == StopRequested) onStopRequested();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
