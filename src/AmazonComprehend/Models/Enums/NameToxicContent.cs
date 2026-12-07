using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

/// <summary>
/// The name of the toxic content type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameToxicContent>))]
public sealed class NameToxicContent : OpenStringEnum<NameToxicContent>
{
    private NameToxicContent(string value) : base(value)
    {
    }

    public static readonly NameToxicContent Graphic = new("GRAPHIC");

    public static readonly NameToxicContent HarassmentOrAbuse = new("HARASSMENT_OR_ABUSE");

    public static readonly NameToxicContent HateSpeech = new("HATE_SPEECH");

    public static readonly NameToxicContent Insult = new("INSULT");

    public static readonly NameToxicContent Profanity = new("PROFANITY");

    public static readonly NameToxicContent Sexual = new("SEXUAL");

    public static readonly NameToxicContent ViolenceOrThreat = new("VIOLENCE_OR_THREAT");

    public TResult Match<TResult>(Func<TResult> onGraphic,
        Func<TResult> onHarassmentOrAbuse,
        Func<TResult> onHateSpeech,
        Func<TResult> onInsult,
        Func<TResult> onProfanity,
        Func<TResult> onSexual,
        Func<TResult> onViolenceOrThreat,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Graphic => onGraphic(),
            _ when this == HarassmentOrAbuse => onHarassmentOrAbuse(),
            _ when this == HateSpeech => onHateSpeech(),
            _ when this == Insult => onInsult(),
            _ when this == Profanity => onProfanity(),
            _ when this == Sexual => onSexual(),
            _ when this == ViolenceOrThreat => onViolenceOrThreat(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraphic,
        Action onHarassmentOrAbuse,
        Action onHateSpeech,
        Action onInsult,
        Action onProfanity,
        Action onSexual,
        Action onViolenceOrThreat,
        Action<string> otherwise)
    {
        if (this == Graphic) onGraphic();
        else if (this == HarassmentOrAbuse) onHarassmentOrAbuse();
        else if (this == HateSpeech) onHateSpeech();
        else if (this == Insult) onInsult();
        else if (this == Profanity) onProfanity();
        else if (this == Sexual) onSexual();
        else if (this == ViolenceOrThreat) onViolenceOrThreat();
        else otherwise(Value);
    }
}
