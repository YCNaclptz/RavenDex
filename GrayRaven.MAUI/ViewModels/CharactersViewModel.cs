using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GrayRaven.MAUI.Models;
using GrayRaven.MAUI.Services;
using GrayRaven.MAUI.Views;

namespace GrayRaven.MAUI.ViewModels
{
    public partial class CharactersViewModel : ObservableObject
    {
        private readonly PgrApiService _pgrApiService;
        private List<Character> _allCharacters;
        
        [ObservableProperty]
        ObservableCollection<Character> _characters;

        [ObservableProperty]
        bool _isBusy;

        [ObservableProperty]
        string _searchText;

        [ObservableProperty]
        ObservableCollection<string> _ranks;

        [ObservableProperty]
        ObservableCollection<string> _classes;

        [ObservableProperty]
        ObservableCollection<string> _weapons;

        [ObservableProperty]
        string _selectedRank;

        [ObservableProperty]
        string _selectedClass;

        [ObservableProperty]
        string _selectedWeapon;

        public CharactersViewModel(PgrApiService pgrApiService)
        {
            _pgrApiService = pgrApiService;
            _allCharacters = new List<Character>();
            _characters = new ObservableCollection<Character>();
            _ranks = new ObservableCollection<string>();
            _classes = new ObservableCollection<string>();
            _weapons = new ObservableCollection<string>();
            _searchText = string.Empty;
            _selectedRank = string.Empty;
            _selectedClass = string.Empty;
            _selectedWeapon = string.Empty;
            InitialLoadCommand = new AsyncRelayCommand(() => LoadCharactersAsync(false));
            LoadCharactersCommand = new AsyncRelayCommand(() => LoadCharactersAsync(true));
            ClearFiltersCommand = new RelayCommand(ClearFilters);
        }

        public IAsyncRelayCommand InitialLoadCommand { get; }
        public IAsyncRelayCommand LoadCharactersCommand { get; }
        public IRelayCommand ClearFiltersCommand { get; }

        private async Task LoadCharactersAsync(bool forceRefresh)
        {
            if (IsBusy)
                return;

            IsBusy = true;
            var characters = await _pgrApiService.GetCharactersAsync(forceRefresh);
            
            if(characters.Count > 0)
            {
                _allCharacters = characters;
                if (Ranks.Count == 0) // Populate filters only on first load
                {
                    PopulateFilterCollections();
                }
                ApplyFiltersAndSearch();
            }
            
            IsBusy = false;
        }

        private void PopulateFilterCollections()
        {
            Ranks.Clear();
            Classes.Clear();
            Weapons.Clear();

            Ranks.Add("All");
            Classes.Add("All");
            Weapons.Add("All");

            _allCharacters.Select(c => c.Rank).Distinct().ToList().ForEach(r => Ranks.Add(r));
            _allCharacters.Select(c => c.Class).Distinct().ToList().ForEach(c => Classes.Add(c));
            _allCharacters.Select(c => c.Weapon).Distinct().ToList().ForEach(w => Weapons.Add(w));

            SelectedRank = "All";
            SelectedClass = "All";
            SelectedWeapon = "All";
        }

        private void ApplyFiltersAndSearch()
        {
            var query = _allCharacters.AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                query = query.Where(c => c.Name.Contains(SearchText, System.StringComparison.OrdinalIgnoreCase) || 
                                           c.Title.Contains(SearchText, System.StringComparison.OrdinalIgnoreCase));
            }

            if (SelectedRank != "All" && !string.IsNullOrEmpty(SelectedRank))
            {
                query = query.Where(c => c.Rank == SelectedRank);
            }

            if (SelectedClass != "All" && !string.IsNullOrEmpty(SelectedClass))
            {
                query = query.Where(c => c.Class == SelectedClass);
            }

            if (SelectedWeapon != "All" && !string.IsNullOrEmpty(SelectedWeapon))
            {
                query = query.Where(c => c.Weapon == SelectedWeapon);
            }

            Characters.Clear();
            foreach (var character in query)
            {
                Characters.Add(character);
            }
        }

        private void ClearFilters()
        {
            SearchText = string.Empty;
            SelectedRank = "All";
            SelectedClass = "All";
            SelectedWeapon = "All";
            ApplyFiltersAndSearch();
        }

        partial void OnSearchTextChanged(string value)
        {
            ApplyFiltersAndSearch();
        }

        partial void OnSelectedRankChanged(string value)
        {
            ApplyFiltersAndSearch();
        }

        partial void OnSelectedClassChanged(string value)
        {
            ApplyFiltersAndSearch();
        }

        partial void OnSelectedWeaponChanged(string value)
        {
            ApplyFiltersAndSearch();
        }

        [RelayCommand]
        async Task GoToDetails(Character character)
        {
            if (character == null)
            return;

            await Shell.Current.GoToAsync(nameof(CharacterDetailsPage), true, new Dictionary<string, object>
            {
                {"Character", character }
            });
        }
    }
}
