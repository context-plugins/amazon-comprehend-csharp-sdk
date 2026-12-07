using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

/// <summary>
/// Identifies the part of speech that the token represents.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TagPartOfSpeechTag>))]
public sealed class TagPartOfSpeechTag : OpenStringEnum<TagPartOfSpeechTag>
{
    private TagPartOfSpeechTag(string value) : base(value)
    {
    }

    public static readonly TagPartOfSpeechTag Adj = new("ADJ");

    public static readonly TagPartOfSpeechTag Adp = new("ADP");

    public static readonly TagPartOfSpeechTag Adv = new("ADV");

    public static readonly TagPartOfSpeechTag Aux = new("AUX");

    public static readonly TagPartOfSpeechTag Conj = new("CONJ");

    public static readonly TagPartOfSpeechTag Cconj = new("CCONJ");

    public static readonly TagPartOfSpeechTag Det = new("DET");

    public static readonly TagPartOfSpeechTag Intj = new("INTJ");

    public static readonly TagPartOfSpeechTag Noun = new("NOUN");

    public static readonly TagPartOfSpeechTag Num = new("NUM");

    public static readonly TagPartOfSpeechTag O = new("O");

    public static readonly TagPartOfSpeechTag Part = new("PART");

    public static readonly TagPartOfSpeechTag Pron = new("PRON");

    public static readonly TagPartOfSpeechTag Propn = new("PROPN");

    public static readonly TagPartOfSpeechTag Punct = new("PUNCT");

    public static readonly TagPartOfSpeechTag Sconj = new("SCONJ");

    public static readonly TagPartOfSpeechTag Sym = new("SYM");

    public static readonly TagPartOfSpeechTag Verb = new("VERB");

    public TResult Match<TResult>(Func<TResult> onAdj,
        Func<TResult> onAdp,
        Func<TResult> onAdv,
        Func<TResult> onAux,
        Func<TResult> onConj,
        Func<TResult> onCconj,
        Func<TResult> onDet,
        Func<TResult> onIntj,
        Func<TResult> onNoun,
        Func<TResult> onNum,
        Func<TResult> onO,
        Func<TResult> onPart,
        Func<TResult> onPron,
        Func<TResult> onPropn,
        Func<TResult> onPunct,
        Func<TResult> onSconj,
        Func<TResult> onSym,
        Func<TResult> onVerb,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Adj => onAdj(),
            _ when this == Adp => onAdp(),
            _ when this == Adv => onAdv(),
            _ when this == Aux => onAux(),
            _ when this == Conj => onConj(),
            _ when this == Cconj => onCconj(),
            _ when this == Det => onDet(),
            _ when this == Intj => onIntj(),
            _ when this == Noun => onNoun(),
            _ when this == Num => onNum(),
            _ when this == O => onO(),
            _ when this == Part => onPart(),
            _ when this == Pron => onPron(),
            _ when this == Propn => onPropn(),
            _ when this == Punct => onPunct(),
            _ when this == Sconj => onSconj(),
            _ when this == Sym => onSym(),
            _ when this == Verb => onVerb(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdj,
        Action onAdp,
        Action onAdv,
        Action onAux,
        Action onConj,
        Action onCconj,
        Action onDet,
        Action onIntj,
        Action onNoun,
        Action onNum,
        Action onO,
        Action onPart,
        Action onPron,
        Action onPropn,
        Action onPunct,
        Action onSconj,
        Action onSym,
        Action onVerb,
        Action<string> otherwise)
    {
        if (this == Adj) onAdj();
        else if (this == Adp) onAdp();
        else if (this == Adv) onAdv();
        else if (this == Aux) onAux();
        else if (this == Conj) onConj();
        else if (this == Cconj) onCconj();
        else if (this == Det) onDet();
        else if (this == Intj) onIntj();
        else if (this == Noun) onNoun();
        else if (this == Num) onNum();
        else if (this == O) onO();
        else if (this == Part) onPart();
        else if (this == Pron) onPron();
        else if (this == Propn) onPropn();
        else if (this == Punct) onPunct();
        else if (this == Sconj) onSconj();
        else if (this == Sym) onSym();
        else if (this == Verb) onVerb();
        else otherwise(Value);
    }
}
