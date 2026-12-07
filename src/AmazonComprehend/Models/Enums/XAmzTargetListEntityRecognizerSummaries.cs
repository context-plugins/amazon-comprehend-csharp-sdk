using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListEntityRecognizerSummaries>))]
public sealed class XAmzTargetListEntityRecognizerSummaries : OpenStringEnum<XAmzTargetListEntityRecognizerSummaries>
{
    private XAmzTargetListEntityRecognizerSummaries(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListEntityRecognizerSummaries Comprehend20171127ListEntityRecognizerSummaries = new(
        "Comprehend_20171127.ListEntityRecognizerSummaries");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127ListEntityRecognizerSummaries,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Comprehend20171127ListEntityRecognizerSummaries => onComprehend20171127ListEntityRecognizerSummaries(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127ListEntityRecognizerSummaries, Action<string> otherwise)
    {
        if (this ==
            Comprehend20171127ListEntityRecognizerSummaries) onComprehend20171127ListEntityRecognizerSummaries();
        else otherwise(Value);
    }
}
