using Plex.Api.Helpers;
using System.Text.Json.Serialization;

namespace Plex.Api.Models
{
    /// <summary>
    /// Director Plex Object
    /// </summary>
    public class Director
    {
        [JsonPropertyName("id")]
        [JsonConverter(typeof(IntValueConverter))]
        public int Id { get; set; }

        [JsonPropertyName("filter")]
        public string Filter { get; set; }

        [JsonPropertyName("tag")]
        public string Tag { get; set; }
    }
}