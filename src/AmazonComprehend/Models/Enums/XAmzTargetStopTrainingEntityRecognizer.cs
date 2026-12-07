using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopTrainingEntityRecognizer>))]
public sealed class XAmzTargetStopTrainingEntityRecognizer : OpenStringEnum<XAmzTargetStopTrainingEntityRecognizer>
{
    private XAmzTargetStopTrainingEntityRecognizer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopTrainingEntityRecognizer Comprehend20171127StopTrainingEntityRecognizer = new(
        "Comprehend_20171127.StopTrainingEntityRecognizer");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127StopTrainingEntityRecognizer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Comprehend20171127StopTrainingEntityRecognizer => onComprehend20171127StopTrainingEntityRecognizer(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127StopTrainingEntityRecognizer, Action<string> otherwise)
    {
        if (this == Comprehend20171127StopTrainingEntityRecognizer) onComprehend20171127StopTrainingEntityRecognizer();
        else otherwise(Value);
    }
}
