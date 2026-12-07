using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

/// <summary>
/// The language of the input documents. You can specify any of the primary languages supported by Amazon Comprehend. All documents must be in the same language.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LanguageCodeVariantOuongj>))]
public sealed class LanguageCodeVariantOuongj : OpenStringEnum<LanguageCodeVariantOuongj>
{
    private LanguageCodeVariantOuongj(string value) : base(value)
    {
    }

    public static readonly LanguageCodeVariantOuongj En = new("en");

    public static readonly LanguageCodeVariantOuongj Es = new("es");

    public static readonly LanguageCodeVariantOuongj Fr = new("fr");

    public static readonly LanguageCodeVariantOuongj De = new("de");

    public static readonly LanguageCodeVariantOuongj It = new("it");

    public static readonly LanguageCodeVariantOuongj Pt = new("pt");

    public static readonly LanguageCodeVariantOuongj Ar = new("ar");

    public static readonly LanguageCodeVariantOuongj Hi = new("hi");

    public static readonly LanguageCodeVariantOuongj Ja = new("ja");

    public static readonly LanguageCodeVariantOuongj Ko = new("ko");

    public static readonly LanguageCodeVariantOuongj Zh = new("zh");

    public static readonly LanguageCodeVariantOuongj ZhTw = new("zh-TW");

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
