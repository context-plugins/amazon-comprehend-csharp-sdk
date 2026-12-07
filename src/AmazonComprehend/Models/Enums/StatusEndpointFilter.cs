using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

/// <summary>
/// Specifies the status of the endpoint being returned. Possible values are: Creating, Ready, Updating, Deleting, Failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusEndpointFilter>))]
public sealed class StatusEndpointFilter : OpenStringEnum<StatusEndpointFilter>
{
    private StatusEndpointFilter(string value) : base(value)
    {
    }

    public static readonly StatusEndpointFilter Creating = new("CREATING");

    public static readonly StatusEndpointFilter Deleting = new("DELETING");

    public static readonly StatusEndpointFilter Failed = new("FAILED");

    public static readonly StatusEndpointFilter InService = new("IN_SERVICE");

    public static readonly StatusEndpointFilter Updating = new("UPDATING");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onDeleting,
        Func<TResult> onFailed,
        Func<TResult> onInService,
        Func<TResult> onUpdating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Failed => onFailed(),
            _ when this == InService => onInService(),
            _ when this == Updating => onUpdating(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onDeleting,
        Action onFailed,
        Action onInService,
        Action onUpdating,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Deleting) onDeleting();
        else if (this == Failed) onFailed();
        else if (this == InService) onInService();
        else if (this == Updating) onUpdating();
        else otherwise(Value);
    }
}
