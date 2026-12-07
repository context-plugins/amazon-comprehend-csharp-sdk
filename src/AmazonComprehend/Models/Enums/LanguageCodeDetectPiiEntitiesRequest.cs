using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

/// <summary>
/// The language of the input text. Enter the language code for English (en) or Spanish (es).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LanguageCodeDetectPiiEntitiesRequest>))]
public sealed class LanguageCodeDetectPiiEntitiesRequest : OpenStringEnum<LanguageCodeDetectPiiEntitiesRequest>
{
    private LanguageCodeDetectPiiEntitiesRequest(string value) : base(value)
    {
    }

    public static readonly LanguageCodeDetectPiiEntitiesRequest En = new("en");

    public static readonly LanguageCodeDetectPiiEntitiesRequest Es = new("es");

    public static readonly LanguageCodeDetectPiiEntitiesRequest Fr = new("fr");

    public static readonly LanguageCodeDetectPiiEntitiesRequest De = new("de");

    public static readonly LanguageCodeDetectPiiEntitiesRequest It = new("it");

    public static readonly LanguageCodeDetectPiiEntitiesRequest Pt = new("pt");

    public static readonly LanguageCodeDetectPiiEntitiesRequest Ar = new("ar");

    public static readonly LanguageCodeDetectPiiEntitiesRequest Hi = new("hi");

    public static readonly LanguageCodeDetectPiiEntitiesRequest Ja = new("ja");

    public static readonly LanguageCodeDetectPiiEntitiesRequest Ko = new("ko");

    public static readonly LanguageCodeDetectPiiEntitiesRequest Zh = new("zh");

    public static readonly LanguageCodeDetectPiiEntitiesRequest ZhTw = new("zh-TW");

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
