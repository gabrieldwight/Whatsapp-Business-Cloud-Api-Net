using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WhatsappBusiness.CloudApi.TemplateGroups.Requests
{
    public class CreateTemplateGroupRequest
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string Description { get; set; }

        [JsonPropertyName("whatsapp_business_templates")]
        public List<string> WhatsAppBusinessTemplates { get; set; }
    }
}
