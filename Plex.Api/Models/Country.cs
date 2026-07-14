using Plex.Api.Helpers;
using System.Text.Json.Serialization;

namespace Plex.Api.Models
{
    public class Country
    {
        [JsonPropertyName("id")]
        [JsonConverter(typeof(IntValueConverter))]
        public int Id { get; set; }

        [JsonPropertyName("tag")]
        public string Tag { get; set; }
    }
}