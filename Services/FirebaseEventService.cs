using EventUserApp.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace EventUserApp.Services
{
    public class FirebaseEventService
    {
        private readonly HttpClient _httpClient = new();

        private const string DatabaseUrl = "https://coursework-em-default-rtdb.asia-southeast1.firebasedatabase.app";

        public async Task<List<EventItem>> GetEventsAsync()
        {
            var url = $"{DatabaseUrl}/events.json";
            var response = await _httpClient.GetAsync(url);
            var rawJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"HTTP {(int)response.StatusCode}: {rawJson}");
            }

            if (string.IsNullOrWhiteSpace(rawJson) || rawJson == "null")
            {
                return new List<EventItem>();
            }

            try
            {
                var list = JsonSerializer.Deserialize<List<EventItem?>>(rawJson);
                if (list == null || list.Count == 0)
                {
                    return new List<EventItem>();
                }

                return list
                    .Where(e => e != null)
                    .Select((e, index) =>
                    {
                        var item = e!;
                        if (item.Id == 0)
                        {
                            item.Id = index + 1;
                        }
                        return item;
                    })
                    .OrderBy(e => e.Id)
                    .ToList();
            }
            catch (JsonException ex)
            {
                var preview = rawJson.Length > 200 ? rawJson[..200] + "..." : rawJson;
                throw new Exception($"{ex.Message} | Raw: {preview}");
            }
        }
    }
}
