using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

/// <summary>
/// The dataset status. While the system creates the dataset, the status is CREATING. When the dataset is ready to use, the status changes to COMPLETED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDatasetProperties>))]
public sealed class StatusDatasetProperties : OpenStringEnum<StatusDatasetProperties>
{
    private StatusDatasetProperties(string value) : base(value)
    {
    }

    public static readonly StatusDatasetProperties Creating = new("CREATING");

    public static readonly StatusDatasetProperties Completed = new("COMPLETED");

    public static readonly StatusDatasetProperties Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating, Action onCompleted, Action onFailed, Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
