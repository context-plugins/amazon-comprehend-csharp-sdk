using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Extensions;
using AmazonComprehend.Core.Models;
using AmazonComprehend.Models.Enums;

namespace AmazonComprehend.Models;

public record StartPiiEntitiesDetectionJobRequest
{
    [JsonPropertyName("InputDataConfig")]
    public required InputDataConfig InputDataConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("OutputDataConfig")]
    public required OutputDataConfig OutputDataConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether the output provides the locations (offsets) of PII entities or a file in which PII entities are redacted.
    /// </summary>
    [JsonPropertyName("Mode")]
    public required ModeOnlyredaction Mode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedactionConfig")]
    public RedactionConfig? RedactionConfig { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that grants Amazon Comprehend read access to your input data.
    /// </summary>
    [JsonPropertyName("DataAccessRoleArn")]
    public required string DataAccessRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JobName")]
    public string? JobName { get; init; }

    /// <summary>
    /// The language of the input documents. Enter the language code for English (en) or Spanish (es).
    /// </summary>
    [JsonPropertyName("LanguageCode")]
    public required LanguageCodeStartPiiEntitiesDetectionJobRequest LanguageCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier for the request. If you don't set the client request token, Amazon Comprehend generates one.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientRequestToken")]
    public string? ClientRequestToken { get; init; }

    /// <summary>
    /// Tags to associate with the PII entities detection job. A tag is a key-value pair that adds metadata to a resource used by Amazon Comprehend. For example, a tag with "Sales" as the key might be added to a resource to indicate its use by the sales department.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StartPiiEntitiesDetectionJobRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InputDataConfig.ValueEquals(other.InputDataConfig)
            && OutputDataConfig.ValueEquals(other.OutputDataConfig)
            && Mode.ValueEquals(other.Mode)
            && RedactionConfig.ValueEquals(other.RedactionConfig)
            && DataAccessRoleArn.ValueEquals(other.DataAccessRoleArn)
            && JobName.ValueEquals(other.JobName)
            && LanguageCode.ValueEquals(other.LanguageCode)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InputDataConfig);
        hash.AddValue(OutputDataConfig);
        hash.AddValue(Mode);
        hash.AddValue(RedactionConfig);
        hash.AddValue(DataAccessRoleArn);
        hash.AddValue(JobName);
        hash.AddValue(LanguageCode);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
