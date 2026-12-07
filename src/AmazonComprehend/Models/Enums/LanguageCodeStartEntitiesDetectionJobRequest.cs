using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

/// <summary>
/// The language of the input documents. All documents must be in the same language. You can specify any of the languages supported by Amazon Comprehend. If custom entities recognition is used, this parameter is ignored and the language used for training the model is used instead.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LanguageCodeStartEntitiesDetectionJobRequest>))]
public sealed class LanguageCodeStartEntitiesDetectionJobRequest : OpenStringEnum<LanguageCodeStartEntitiesDetectionJobRequest>
{
    private LanguageCodeStartEntitiesDetectionJobRequest(string value) : base(value)
    {
    }

    public static readonly LanguageCodeStartEntitiesDetectionJobRequest En = new("en");

    public static readonly LanguageCodeStartEntitiesDetectionJobRequest Es = new("es");

    public static readonly LanguageCodeStartEntitiesDetectionJobRequest Fr = new("fr");

    public static readonly LanguageCodeStartEntitiesDetectionJobRequest De = new("de");

    public static readonly LanguageCodeStartEntitiesDetectionJobRequest It = new("it");

    public static readonly LanguageCodeStartEntitiesDetectionJobRequest Pt = new("pt");

    public static readonly LanguageCodeStartEntitiesDetectionJobRequest Ar = new("ar");

    public static readonly LanguageCodeStartEntitiesDetectionJobRequest Hi = new("hi");

    public static readonly LanguageCodeStartEntitiesDetectionJobRequest Ja = new("ja");

    public static readonly LanguageCodeStartEntitiesDetectionJobRequest Ko = new("ko");

    public static readonly LanguageCodeStartEntitiesDetectionJobRequest Zh = new("zh");

    public static readonly LanguageCodeStartEntitiesDetectionJobRequest ZhTw = new("zh-TW");

    public TResult Match<TResult>(Func<TResult> onEn,
        Func<TResult> onEs,
        Func<TResult> onFr,
        Func<TResult> onDe,
        Func<TResult> onIt,
        Func<TResult> onPt,
        Func<TResult> onAr,
        Func<TResult> onHi,
        Func<TResult> onJa,
        Func<TResult> onKo,
        Func<TResult> onZh,
        Func<TResult> onZhTw,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == En => onEn(),
            _ when this == Es => onEs(),
            _ when this == Fr => onFr(),
            _ when this == De => onDe(),
            _ when this == It => onIt(),
            _ when this == Pt => onPt(),
            _ when this == Ar => onAr(),
            _ when this == Hi => onHi(),
            _ when this == Ja => onJa(),
            _ when this == Ko => onKo(),
            _ when this == Zh => onZh(),
            _ when this == ZhTw => onZhTw(),
            _ => otherwise(Value)
        };

    public void Match(Action onEn,
        Action onEs,
        Action onFr,
        Action onDe,
        Action onIt,
        Action onPt,
        Action onAr,
        Action onHi,
        Action onJa,
        Action onKo,
        Action onZh,
        Action onZhTw,
        Action<string> otherwise)
    {
        if (this == En) onEn();
        else if (this == Es) onEs();
        else if (this == Fr) onFr();
        else if (this == De) onDe();
        else if (this == It) onIt();
        else if (this == Pt) onPt();
        else if (this == Ar) onAr();
        else if (this == Hi) onHi();
        else if (this == Ja) onJa();
        else if (this == Ko) onKo();
        else if (this == Zh) onZh();
        else if (this == ZhTw) onZhTw();
        else otherwise(Value);
    }
}
