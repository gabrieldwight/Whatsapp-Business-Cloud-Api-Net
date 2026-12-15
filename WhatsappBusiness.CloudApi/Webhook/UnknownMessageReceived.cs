using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WhatsappBusiness.CloudApi.Webhook
{
    /// <summary>
    /// A message you received from a customer that is not supported.
    /// </summary>
    public class UnknownMessage : GenericMessage
    {

        [JsonPropertyName("errors")]
        public List<Error> Errors { get; set; }

        [JsonPropertyName("unsupported")]
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public Unsupported Unsupported { get; set; }
	}

    public class Error
    {
        [JsonPropertyName("code")]
        public long Code { get; set; }

        [JsonPropertyName("details")]
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public string Details { get; set; }

        [JsonPropertyName("error_data")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ErrorData ErrorData { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("message")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public string Message { get; set; }
	}

    public class Unsupported
    {
        [JsonPropertyName("type")]
        public string Type { get; set; }
	}

}