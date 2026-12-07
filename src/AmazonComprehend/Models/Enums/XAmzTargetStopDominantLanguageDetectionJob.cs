using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopDominantLanguageDetectionJob>))]
public sealed class XAmzTargetStopDominantLanguageDetectionJob : OpenStringEnum<XAmzTargetStopDominantLanguageDetectionJob>
{
    private XAmzTargetStopDominantLanguageDetectionJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopDominantLanguageDetectionJob Comprehend20171127StopDominantLanguageDetectionJob = new(
        "Comprehend_20171127.StopDominantLanguageDetectionJob");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127StopDominantLanguageDetectionJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Comprehend20171127StopDominantLanguageDetectionJob => onComprehend20171127StopDominantLanguageDetectionJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127StopDominantLanguageDetectionJob, Action<string> otherwise)
    {
        if (this ==
            Comprehend20171127StopDominantLanguageDetectionJob) onComprehend20171127StopDominantLanguageDetectionJob();
        else otherwise(Value);
    }
}
