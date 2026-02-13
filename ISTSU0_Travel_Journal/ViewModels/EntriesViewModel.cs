using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using ISTSU0_Travel_Journal.Models;
using ISTSU0_Travel_Journal.Services;

namespace ISTSU0_Travel_Journal.ViewModels
{
    public partial class EntriesViewModel : ViewModelBase
    {
        private readonly IJournalApi api;
        private bool isBusy;
        public bool IsBusy
        {
            get => isBusy;
            set => Set(ref isBusy, value);
        }
        private JournalEntry? selectedEntry;
        public JournalEntry? SelectedEntry
        {
            get => selectedEntry;
            set
            {
                Set(ref selectedEntry, value);
                if (value != null)
                {
                    SelectEntryAsync(value);
                }
            }
        }
        public ObservableCollection<JournalEntry> Entries { get; } = new();
        public ICommand LoadCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand SelectedEntryCommand { get; }
        public ICommand MapCommand { get; }

        public EntriesViewModel(IJournalApi apiService)
        {
            api = apiService;
            LoadCommand = new Command(async () => await LoadAsync());
            AddCommand = new Command(async () => await AddAsync());
            RefreshCommand = LoadCommand;
            MapCommand = new Command(async () => await OpenMapAsync());
        }
        public async Task LoadAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                Entries.Clear();
                var list = await api.GetEntriesAsync();
                foreach (var entry in list)
                    Entries.Add(entry);
            }
            finally
            {
                IsBusy = false;
            }
        }
        private async Task AddAsync()
        {
            await Shell.Current.GoToAsync("entrydetail");
        }
        private async void SelectEntryAsync(JournalEntry entry)
        {
            if (entry == null) return;
            await Shell.Current.GoToAsync($"entrydetail?id={entry.Id}");
            SelectedEntry = null;
        }
        private async Task OpenMapAsync()
        {
            await Shell.Current.GoToAsync("map");
        }
    }
}
