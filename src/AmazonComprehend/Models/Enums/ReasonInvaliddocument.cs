using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ReasonInvaliddocument>))]
public sealed class ReasonInvaliddocument : OpenStringEnum<ReasonInvaliddocument>
{
    private ReasonInvaliddocument(string value) : base(value)
    {
    }

    public static readonly ReasonInvaliddocument InvalidDocument = new("INVALID_DOCUMENT");

    public TResult Match<TResult>(Func<TResult> onInvalidDocument, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InvalidDocument => onInvalidDocument(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvalidDocument, Action<string> otherwise)
    {
        if (this == InvalidDocument) onInvalidDocument();
        else otherwise(Value);
    }
}
