using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

/// <summary>
/// The current status of the targeted sentiment detection job. If the status is FAILED, the Messages field shows the reason for the failure.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JobStatusTargetedSentimentDetectionJobProperties>))]
public sealed class JobStatusTargetedSentimentDetectionJobProperties : OpenStringEnum<JobStatusTargetedSentimentDetectionJobProperties>
{
    private JobStatusTargetedSentimentDetectionJobProperties(string value) : base(value)
    {
    }

    public static readonly JobStatusTargetedSentimentDetectionJobProperties Submitted = new("SUBMITTED");

    public static readonly JobStatusTargetedSentimentDetectionJobProperties InProgress = new("IN_PROGRESS");

    public static readonly JobStatusTargetedSentimentDetectionJobProperties Completed = new("COMPLETED");

    public static readonly JobStatusTargetedSentimentDetectionJobProperties Failed = new("FAILED");

    public static readonly JobStatusTargetedSentimentDetectionJobProperties StopRequested = new("STOP_REQUESTED");

    public static readonly JobStatusTargetedSentimentDetectionJobProperties Stopped = new("STOPPED");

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
