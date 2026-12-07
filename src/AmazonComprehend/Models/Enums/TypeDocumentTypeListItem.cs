using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

/// <summary>
/// Document type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeDocumentTypeListItem>))]
public sealed class TypeDocumentTypeListItem : OpenStringEnum<TypeDocumentTypeListItem>
{
    private TypeDocumentTypeListItem(string value) : base(value)
    {
    }

    public static readonly TypeDocumentTypeListItem NativePdf = new("NATIVE_PDF");

    public static readonly TypeDocumentTypeListItem ScannedPdf = new("SCANNED_PDF");

    public static readonly TypeDocumentTypeListItem MsWord = new("MS_WORD");

    public static readonly TypeDocumentTypeListItem Image = new("IMAGE");

    public static readonly TypeDocumentTypeListItem PlainText = new("PLAIN_TEXT");

    public static readonly TypeDocumentTypeListItem TextractDetectDocumentTextJson = new(
        "TEXTRACT_DETECT_DOCUMENT_TEXT_JSON");

    public static readonly TypeDocumentTypeListItem TextractAnalyzeDocumentJson = new("TEXTRACT_ANALYZE_DOCUMENT_JSON");

    public TResult Match<TResult>(Func<TResult> onNativePdf,
        Func<TResult> onScannedPdf,
        Func<TResult> onMsWord,
        Func<TResult> onImage,
        Func<TResult> onPlainText,
        Func<TResult> onTextractDetectDocumentTextJson,
        Func<TResult> onTextractAnalyzeDocumentJson,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NativePdf => onNativePdf(),
            _ when this == ScannedPdf => onScannedPdf(),
            _ when this == MsWord => onMsWord(),
            _ when this == Image => onImage(),
            _ when this == PlainText => onPlainText(),
            _ when this == TextractDetectDocumentTextJson => onTextractDetectDocumentTextJson(),
            _ when this == TextractAnalyzeDocumentJson => onTextractAnalyzeDocumentJson(),
            _ => otherwise(Value)
        };

    public void Match(Action onNativePdf,
        Action onScannedPdf,
        Action onMsWord,
        Action onImage,
        Action onPlainText,
        Action onTextractDetectDocumentTextJson,
        Action onTextractAnalyzeDocumentJson,
        Action<string> otherwise)
    {
        if (this == NativePdf) onNativePdf();
        else if (this == ScannedPdf) onScannedPdf();
        else if (this == MsWord) onMsWord();
        else if (this == Image) onImage();
        else if (this == PlainText) onPlainText();
        else if (this == TextractDetectDocumentTextJson) onTextractDetectDocumentTextJson();
        else if (this == TextractAnalyzeDocumentJson) onTextractAnalyzeDocumentJson();
        else otherwise(Value);
    }
}
