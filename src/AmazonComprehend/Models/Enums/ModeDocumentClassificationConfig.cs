using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

/// <summary>
/// Classification mode indicates whether the documents are MULTI_CLASS or MULTI_LABEL.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModeDocumentClassificationConfig>))]
public sealed class ModeDocumentClassificationConfig : OpenStringEnum<ModeDocumentClassificationConfig>
{
    private ModeDocumentClassificationConfig(string value) : base(value)
    {
    }

    public static readonly ModeDocumentClassificationConfig MultiClass = new("MULTI_CLASS");

    public static readonly ModeDocumentClassificationConfig MultiLabel = new("MULTI_LABEL");

    public TResult Match<TResult>(Func<TResult> onMultiClass,
        Func<TResult> onMultiLabel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MultiClass => onMultiClass(),
            _ when this == MultiLabel => onMultiLabel(),
            _ => otherwise(Value)
        };

    public void Match(Action onMultiClass, Action onMultiLabel, Action<string> otherwise)
    {
        if (this == MultiClass) onMultiClass();
        else if (this == MultiLabel) onMultiLabel();
        else otherwise(Value);
    }
}
