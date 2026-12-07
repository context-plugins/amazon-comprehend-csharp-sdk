using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

/// <summary>
/// The current status of the topic detection job. If the status is Failed, the reason for the failure is shown in the Message field.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JobStatusTopicsDetectionJobProperties>))]
public sealed class JobStatusTopicsDetectionJobProperties : OpenStringEnum<JobStatusTopicsDetectionJobProperties>
{
    private JobStatusTopicsDetectionJobProperties(string value) : base(value)
    {
    }

    public static readonly JobStatusTopicsDetectionJobProperties Submitted = new("SUBMITTED");

    public static readonly JobStatusTopicsDetectionJobProperties InProgress = new("IN_PROGRESS");

    public static readonly JobStatusTopicsDetectionJobProperties Completed = new("COMPLETED");

    public static readonly JobStatusTopicsDetectionJobProperties Failed = new("FAILED");

    public static readonly JobStatusTopicsDetectionJobProperties StopRequested = new("STOP_REQUESTED");

    public static readonly JobStatusTopicsDetectionJobProperties Stopped = new("STOPPED");

    public TResult Match<TResult>(Func<TResult> onSubmitted,
        Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onStopRequested,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Submitted => onSubmitted(),
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == StopRequested => onStopRequested(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubmitted,
        Action onInProgress,
        Action onCompleted,
        Action onFailed,
        Action onStopRequested,
        Action onStopped,
        Action<string> otherwise)
    {
        if (this == Submitted) onSubmitted();
        else if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == StopRequested) onStopRequested();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
