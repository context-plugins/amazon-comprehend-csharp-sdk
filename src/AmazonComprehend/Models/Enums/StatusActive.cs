using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

/// <summary>
/// The status of the flywheel.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusActive>))]
public sealed class StatusActive : OpenStringEnum<StatusActive>
{
    private StatusActive(string value) : base(value)
    {
    }

    public static readonly StatusActive Creating = new("CREATING");

    public static readonly StatusActive Active = new("ACTIVE");

    public static readonly StatusActive Updating = new("UPDATING");

    public static readonly StatusActive Deleting = new("DELETING");

    public static readonly StatusActive Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onUpdating,
        Action onDeleting,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
