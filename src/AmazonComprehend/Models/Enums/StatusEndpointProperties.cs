using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

/// <summary>
/// Specifies the status of the endpoint. Because the endpoint updates and creation are asynchronous, so customers will need to wait for the endpoint to be Ready status before making inference requests.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusEndpointProperties>))]
public sealed class StatusEndpointProperties : OpenStringEnum<StatusEndpointProperties>
{
    private StatusEndpointProperties(string value) : base(value)
    {
    }

    public static readonly StatusEndpointProperties Creating = new("CREATING");

    public static readonly StatusEndpointProperties Deleting = new("DELETING");

    public static readonly StatusEndpointProperties Failed = new("FAILED");

    public static readonly StatusEndpointProperties InService = new("IN_SERVICE");

    public static readonly StatusEndpointProperties Updating = new("UPDATING");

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
