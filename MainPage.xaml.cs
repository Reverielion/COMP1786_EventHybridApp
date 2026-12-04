using EventUserApp.Models;
using EventUserApp.Services;

namespace EventUserApp
{
    public partial class MainPage : ContentPage
    {
        private readonly FirebaseEventService _eventService = new();
        private readonly FavouriteService _favouriteService = new();

        private List<EventItem> _allEvents = new();
        private bool _showOnlyFavourites = false;

        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadEventsAsync();
        }

        private async Task LoadEventsAsync()
        {
            try
            {
                LblStatus.Text = "Fetching events from Firebase...";
                var events = await _eventService.GetEventsAsync();
                var favIds = _favouriteService.GetFavouriteIds();

                foreach (var ev in events)
                {
                    ev.IsFavourite = favIds.Contains(ev.Id);
                }

                _allEvents = events;
                ApplyFilter();
            }
            catch (Exception ex)
            {
                LblStatus.Text = $"Could not load cloud events: {ex.Message}";
            }
        }

        private void ApplyFilter()
        {
            var query = (SearchBarEvents.Text ?? string.Empty).Trim().ToLowerInvariant();
            var favIds = _favouriteService.GetFavouriteIds();

            var filtered = _allEvents.Where(ev =>
            {
                ev.IsFavourite = favIds.Contains(ev.Id);

                if (_showOnlyFavourites && !ev.IsFavourite)
                    return false;

                if (string.IsNullOrEmpty(query))
                    return true;

                var nameMatch = (ev.Name ?? string.Empty).ToLowerInvariant().Contains(query);
                var dateMatch = (ev.Date ?? string.Empty).ToLowerInvariant().Contains(query);
                return nameMatch || dateMatch;
            }).ToList();

            EventsCollectionView.ItemsSource = filtered;
            LblStatus.Text = filtered.Count == 0
                ? "No matching events found."
                : $"Showing {filtered.Count} event(s)";
        }

        private async void OnRefreshClicked(object? sender, EventArgs e)
        {
            await LoadEventsAsync();
        }

        private void OnToggleFavFilterClicked(object? sender, EventArgs e)
        {
            _showOnlyFavourites = !_showOnlyFavourites;
            BtnToggleFavFilter.Text = _showOnlyFavourites ? "Show All Events" : "Show Favourites Only";
            ApplyFilter();
        }

        private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void OnFavouriteClicked(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is int eventId)
            {
                _favouriteService.ToggleFavourite(eventId);
                ApplyFilter();
            }
        }

        private async void OnEventSelected(object? sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is not EventItem selected)
                return;

            EventsCollectionView.SelectedItem = null;

            var details =
                $"Date: {selected.Date}\n" +
                $"Location: {selected.Location}\n" +
                $"Organiser: {selected.Organiser}\n" +
                $"Type: {selected.Type}\n" +
                $"Status: {selected.Status}\n" +
                $"Contact: {selected.ContactEmail} | {selected.ContactPhone}\n\n" +
                $"Description:\n{selected.Description}";

            await DisplayAlert(selected.Name, details, "OK");
        }
    }
}
