using Plex.Api.Helpers;
using System.Text.Json.Serialization;

namespace Plex.Api.Models
{
    public class Producer
    {
        [JsonConverter(typeof(IntValueConverter))]
        public int Id { get; set; }

        public string Filter { get; set; }
        public string Tag { get; set; }
    }
}