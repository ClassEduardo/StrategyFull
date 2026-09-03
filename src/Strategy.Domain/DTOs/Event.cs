using System.Text.Json.Serialization;

namespace Strategy.Domain.DTOs
{
    public class Event
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;
        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;
    }
}