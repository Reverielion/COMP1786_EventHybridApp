using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace EventUserApp.Models
{
    public class EventItem
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("date")]
        public string Date { get; set; } = string.Empty;

        [JsonPropertyName("location")]
        public string Location { get; set; } = string.Empty;

        [JsonPropertyName("organiser")]
        public string Organiser { get; set; } = string.Empty;

        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("contactEmail")]
        public string ContactEmail { get; set; } = string.Empty;

        [JsonPropertyName("contactPhone")]
        public string ContactPhone { get; set; } = string.Empty;

        // UI-only properties (not in Firebase JSON)
        [JsonIgnore]
        public bool IsFavourite { get; set; }

        [JsonIgnore]
        public string FavouriteIcon => IsFavourite ? "Favourited" : "Set Favourite";
    }
}
