using System.Text.Json.Serialization;

public sealed class TransactionRecordedEventDto
{
    [JsonPropertyName("transactionId")]
    public Guid TransactionId { get; set; }

    [JsonPropertyName("occurredOnUtc")]
    public DateTime OccurredOnUtc { get; set; }
}
