using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetImportModel>))]
public sealed class XAmzTargetImportModel : OpenStringEnum<XAmzTargetImportModel>
{
    private XAmzTargetImportModel(string value) : base(value)
    {
    }

    public static readonly XAmzTargetImportModel Comprehend20171127ImportModel = new("Comprehend_20171127.ImportModel");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127ImportModel, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Comprehend20171127ImportModel => onComprehend20171127ImportModel(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127ImportModel, Action<string> otherwise)
    {
        if (this == Comprehend20171127ImportModel) onComprehend20171127ImportModel();
        else otherwise(Value);
    }
}
