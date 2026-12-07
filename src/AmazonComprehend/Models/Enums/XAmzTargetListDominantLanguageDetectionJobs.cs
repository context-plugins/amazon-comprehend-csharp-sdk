using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDominantLanguageDetectionJobs>))]
public sealed class XAmzTargetListDominantLanguageDetectionJobs : OpenStringEnum<XAmzTargetListDominantLanguageDetectionJobs>
{
    private XAmzTargetListDominantLanguageDetectionJobs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDominantLanguageDetectionJobs Comprehend20171127ListDominantLanguageDetectionJobs = new(
        "Comprehend_20171127.ListDominantLanguageDetectionJobs");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127ListDominantLanguageDetectionJobs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Comprehend20171127ListDominantLanguageDetectionJobs => onComprehend20171127ListDominantLanguageDetectionJobs(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127ListDominantLanguageDetectionJobs, Action<string> otherwise)
    {
        if (this ==
            Comprehend20171127ListDominantLanguageDetectionJobs) onComprehend20171127ListDominantLanguageDetectionJobs();
        else otherwise(Value);
    }
}
