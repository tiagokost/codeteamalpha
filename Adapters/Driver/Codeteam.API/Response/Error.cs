using System.Text.Json.Serialization;

namespace Codeteam.API.Response
{
    public class Error
    {
        [JsonPropertyName("code")]
        public string Code { get; set; }
        [JsonPropertyName("title")]
        public string Title { get; set; }
        [JsonPropertyName("details")]
        public string Message { get; set; }
    }
}
