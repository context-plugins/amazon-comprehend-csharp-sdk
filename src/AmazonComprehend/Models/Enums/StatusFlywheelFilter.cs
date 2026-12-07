using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

/// <summary>
/// Filter the flywheels based on the flywheel status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusFlywheelFilter>))]
public sealed class StatusFlywheelFilter : OpenStringEnum<StatusFlywheelFilter>
{
    private StatusFlywheelFilter(string value) : base(value)
    {
    }

    public static readonly StatusFlywheelFilter Creating = new("CREATING");

    public static readonly StatusFlywheelFilter Active = new("ACTIVE");

    public static readonly StatusFlywheelFilter Updating = new("UPDATING");

    public static readonly StatusFlywheelFilter Deleting = new("DELETING");

    public static readonly StatusFlywheelFilter Failed = new("FAILED");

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
