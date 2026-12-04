using System;
using System.Collections.Generic;
using System.Text;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace EventUserApp.Services
{
    public class FavouriteService
    {
        private const string FavKey = "favourite_event_ids";

        public HashSet<int> GetFavouriteIds()
        {
            var json = Preferences.Get(FavKey, "[]");
            var list = JsonSerializer.Deserialize<List<int>>(json) ?? new List<int>();
            return list.ToHashSet();
        }

        public void ToggleFavourite(int eventId)
        {
            var ids = GetFavouriteIds();
            if (ids.Contains(eventId))
                ids.Remove(eventId);
            else
                ids.Add(eventId);
            Preferences.Set(FavKey, JsonSerializer.Serialize(ids.ToList()));
        }
    }
}
