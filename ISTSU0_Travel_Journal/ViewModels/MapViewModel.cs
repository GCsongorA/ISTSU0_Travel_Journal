using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using ISTSU0_Travel_Journal.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISTSU0_Travel_Journal.ViewModels
{
    public class MapViewModel : ViewModelBase
    {
        private readonly IJournalApi api;

        public MapViewModel(IJournalApi apiService)
        {
            api = apiService;
        }

        public async Task LoadPinsAsync(Microsoft.Maui.Controls.Maps.Map map)
        {
            map.Pins.Clear();

            var entries = await api.GetEntriesAsync();

            foreach (var entry in entries)
            {
                if (entry.Latitude == null || entry.Longitude == null)
                    continue;

                var pin = new Pin
                {
                    Label = entry.Title,
                    Address = entry.Note,
                    Location = new Location(entry.Latitude.Value, entry.Longitude.Value),
                    Type = PinType.Place
                };

                pin.MarkerClicked += async (s, e) =>
                {
                    // Navigate to details
                    await Shell.Current.GoToAsync($"entrydetail?id={entry.Id}");
                };

                map.Pins.Add(pin);
            }

            // Optional: center map on first entry
            var first = entries.FirstOrDefault(e => e.Latitude != null);
            if (first != null)
            {
                map.MoveToRegion(
                    MapSpan.FromCenterAndRadius(
                        new Location(first.Latitude.Value, first.Longitude.Value),
                        Distance.FromKilometers(2)
                    )
                );
            }
        }
    }
}
