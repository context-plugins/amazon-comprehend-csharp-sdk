using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDocumentClassifiers>))]
public sealed class XAmzTargetListDocumentClassifiers : OpenStringEnum<XAmzTargetListDocumentClassifiers>
{
    private XAmzTargetListDocumentClassifiers(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDocumentClassifiers Comprehend20171127ListDocumentClassifiers = new(
        "Comprehend_20171127.ListDocumentClassifiers");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127ListDocumentClassifiers,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Comprehend20171127ListDocumentClassifiers => onComprehend20171127ListDocumentClassifiers(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127ListDocumentClassifiers, Action<string> otherwise)
    {
        if (this == Comprehend20171127ListDocumentClassifiers) onComprehend20171127ListDocumentClassifiers();
        else otherwise(Value);
    }
}
