using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

/// <summary>
/// The status of the document classifier. If the status is TRAINED the classifier is ready to use. If the status is TRAINED_WITH_WARNINGS the classifier training succeeded, but you should review the warnings returned in the CreateDocumentClassifier response. If the status is FAILED you can see additional information about why the classifier wasn't trained in the Message field.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDocumentClassifierProperties>))]
public sealed class StatusDocumentClassifierProperties : OpenStringEnum<StatusDocumentClassifierProperties>
{
    private StatusDocumentClassifierProperties(string value) : base(value)
    {
    }

    public static readonly StatusDocumentClassifierProperties Submitted = new("SUBMITTED");

    public static readonly StatusDocumentClassifierProperties Training = new("TRAINING");

    public static readonly StatusDocumentClassifierProperties Deleting = new("DELETING");

    public static readonly StatusDocumentClassifierProperties StopRequested = new("STOP_REQUESTED");

    public static readonly StatusDocumentClassifierProperties Stopped = new("STOPPED");

    public static readonly StatusDocumentClassifierProperties InError = new("IN_ERROR");

    public static readonly StatusDocumentClassifierProperties Trained = new("TRAINED");

    public static readonly StatusDocumentClassifierProperties TrainedWithWarning = new("TRAINED_WITH_WARNING");

    public TResult Match<TResult>(Func<TResult> onSubmitted,
        Func<TResult> onTraining,
        Func<TResult> onDeleting,
        Func<TResult> onStopRequested,
        Func<TResult> onStopped,
        Func<TResult> onInError,
        Func<TResult> onTrained,
        Func<TResult> onTrainedWithWarning,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Submitted => onSubmitted(),
            _ when this == Training => onTraining(),
            _ when this == Deleting => onDeleting(),
            _ when this == StopRequested => onStopRequested(),
            _ when this == Stopped => onStopped(),
            _ when this == InError => onInError(),
            _ when this == Trained => onTrained(),
            _ when this == TrainedWithWarning => onTrainedWithWarning(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubmitted,
        Action onTraining,
        Action onDeleting,
        Action onStopRequested,
        Action onStopped,
        Action onInError,
        Action onTrained,
        Action onTrainedWithWarning,
        Action<string> otherwise)
    {
        if (this == Submitted) onSubmitted();
        else if (this == Training) onTraining();
        else if (this == Deleting) onDeleting();
        else if (this == StopRequested) onStopRequested();
        else if (this == Stopped) onStopped();
        else if (this == InError) onInError();
        else if (this == Trained) onTrained();
        else if (this == TrainedWithWarning) onTrainedWithWarning();
        else otherwise(Value);
    }
}
