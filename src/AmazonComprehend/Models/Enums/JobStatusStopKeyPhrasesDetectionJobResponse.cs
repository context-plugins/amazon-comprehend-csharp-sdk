using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

/// <summary>
/// Either STOP_REQUESTED if the job is currently running, or STOPPED if the job was previously stopped with the StopKeyPhrasesDetectionJob operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JobStatusStopKeyPhrasesDetectionJobResponse>))]
public sealed class JobStatusStopKeyPhrasesDetectionJobResponse : OpenStringEnum<JobStatusStopKeyPhrasesDetectionJobResponse>
{
    private JobStatusStopKeyPhrasesDetectionJobResponse(string value) : base(value)
    {
    }

    public static readonly JobStatusStopKeyPhrasesDetectionJobResponse Submitted = new("SUBMITTED");

    public static readonly JobStatusStopKeyPhrasesDetectionJobResponse InProgress = new("IN_PROGRESS");

    public static readonly JobStatusStopKeyPhrasesDetectionJobResponse Completed = new("COMPLETED");

    public static readonly JobStatusStopKeyPhrasesDetectionJobResponse Failed = new("FAILED");

    public static readonly JobStatusStopKeyPhrasesDetectionJobResponse StopRequested = new("STOP_REQUESTED");

    public static readonly JobStatusStopKeyPhrasesDetectionJobResponse Stopped = new("STOPPED");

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
