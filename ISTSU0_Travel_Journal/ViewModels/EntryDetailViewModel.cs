using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using ISTSU0_Travel_Journal.Services;

namespace ISTSU0_Travel_Journal.ViewModels
{
    [QueryProperty(nameof(EntryIdString), "id")]
    public class EntryDetailViewModel : ViewModelBase
    {
        private readonly IJournalApi api;
        private int? entryId;
        // This property receives the string from the query parameter
        public string EntryIdString
        {
            set
            {
                if (!string.IsNullOrEmpty(value) && int.TryParse(value, out int id))
                {
                    entryId = id;
                    LoadEntryAsync(id);
                }
            }
        }
        private string? photoPath;
        public string? PhotoPath
        {
            get => photoPath;
            set => Set(ref photoPath, value);
        }

        private double? latitude;
        public double? Latitude
        {
            get => latitude;
            set => Set(ref latitude, value);
        }

        private double? longitude;
        public double? Longitude
        {
            get => longitude;
            set => Set(ref longitude, value);
        }

        private string title = string.Empty;
        public string Title
        {
            get => title;
            set => Set(ref title, value);
        }
        private string content = string.Empty;
        public string Content
        {
            get => content;
            set => Set(ref content, value);
        }
        // Property to control delete button visibility
        public bool IsEditMode => entryId.HasValue;
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand TakePhotoCommand { get; }
        public ICommand CaptureLocationCommand { get; }

        public EntryDetailViewModel(IJournalApi apiService)
        {
            api = apiService;
            SaveCommand = new Command(async () => await SaveAsync());
            DeleteCommand = new Command(async () => await DeleteAsync());
            TakePhotoCommand = new Command(async () => await TakePhotoAsync());
            CaptureLocationCommand = new Command(async () => await CaptureLocationAsync());
        }
        private async Task LoadEntryAsync(int id)
        {
            var entries = await api.GetEntriesAsync();
            var entry = entries.FirstOrDefault(e => e.Id == id);
            if (entry != null)
            {
                Title = entry.Title;
                Content = entry.Note;
                PhotoPath = entry.PhotoPath;
                OnPropertyChanged(nameof(IsEditMode)); // Notify that we're now in edit mode
            }
        }
        private async Task SaveAsync()
        {
            if (entryId.HasValue)
            {
                var entries = await api.GetEntriesAsync();
                var entry = entries.FirstOrDefault(e => e.Id == entryId.Value);
                if (entry != null)
                {
                    entry.Title = this.Title;
                    entry.Note = this.Content;
                    entry.PhotoPath = this.PhotoPath;
                    entry.Latitude = this.Latitude;
                    entry.Longitude = this.Longitude;

                    await api.UpdateAsync(entry);
                }
            }
            else
            {
                await api.CreateAsync(
                    this.Title,
                    this.Content,
                    this.PhotoPath,
                    this.Latitude,
                    this.Longitude
                );
            }

            await Shell.Current.GoToAsync("..");
        }
        private async Task DeleteAsync()
        {
            if (!entryId.HasValue) return;
            bool confirm = await Shell.Current.DisplayAlert(
                "Delete Entry",
                "Are you sure you want to delete this entry?",
                "Delete",
                "Cancel");
            if (confirm)
            {
                await api.DeleteAsync(entryId.Value);
                await Shell.Current.GoToAsync("..");
            }
        }
        private async Task TakePhotoAsync()
        {
            try
            {
                var photo = await MediaPicker.CapturePhotoAsync();

                if (photo == null)
                    return;

                // Save to local app directory
                string localPath = Path.Combine(
                    FileSystem.AppDataDirectory,
                    $"{Guid.NewGuid()}.jpg");

                using Stream source = await photo.OpenReadAsync();
                using FileStream target = File.OpenWrite(localPath);
                await source.CopyToAsync(target);

                PhotoPath = localPath;
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Camera Error", ex.Message, "OK");
            }
        }
        private async Task CaptureLocationAsync()
        {
            try
            {
                var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                }

                if (status != PermissionStatus.Granted)
                {
                    await Shell.Current.DisplayAlert("Permission Denied", "Location permission is required.", "OK");
                    return;
                }

                var location = await Geolocation.GetLastKnownLocationAsync();

                if (location == null)
                {
                    location = await Geolocation.GetLocationAsync(new GeolocationRequest
                    {
                        DesiredAccuracy = GeolocationAccuracy.Medium,
                        Timeout = TimeSpan.FromSeconds(10)
                    });
                }

                if (location != null)
                {
                    Latitude = location.Latitude;
                    Longitude = location.Longitude;
                }
                else
                {
                    await Shell.Current.DisplayAlert("Location Error", "Unable to detect location.", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Location Error", ex.Message, "OK");
            }
        }
    }
}
