using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WhatsappBusiness.CloudApi.Response
{
    public class PricingAnalyticsResponse
    {
        [JsonPropertyName("pricing_analytics")]
        public PricingAnalytics PricingAnalytics { get; set; }

        [JsonPropertyName("id")]
        public string Id { get; set; }
    }

    public class PricingAnalytics
    {
        [JsonPropertyName("data")]
        public List<PricingAnalyticsData> Data { get; set; }
    }

    public class PricingAnalyticsData
    {
        [JsonPropertyName("data_points")]
        public List<PricingAnalyticsDataPoint> DataPoints { get; set; }
    }

    public class PricingAnalyticsDataPoint
    {
        [JsonPropertyName("start")]
        public long Start { get; set; }

        [JsonPropertyName("end")]
        public long End { get; set; }

        [JsonPropertyName("phone_number")]
        public string? PhoneNumber { get; set; }

        [JsonPropertyName("country")]
        public string? Country { get; set; }

        [JsonPropertyName("tier")]
        public string? Tier { get; set; }

        [JsonPropertyName("pricing_type")]
        public string? PricingType { get; set; }

        [JsonPropertyName("pricing_category")]
        public string? PricingCategory { get; set; }

        [JsonPropertyName("volume")]
        public long Volume { get; set; }

        [JsonPropertyName("cost")]
        public double Cost { get; set; }
    }
}
