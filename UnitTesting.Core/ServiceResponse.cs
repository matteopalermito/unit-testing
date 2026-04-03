using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Manager
{
    public class ServiceResponse<TPayload>
    {
        [JsonPropertyName("payload")]
        public TPayload Payload { get; set; }

        [JsonPropertyName("error")]
        public int? Error { get; set; }
    }
}
