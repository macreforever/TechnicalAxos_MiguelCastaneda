using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using TechnicalAxos_MiguelCastaneda.Models;
using TechnicalAxos_MiguelCastaneda.Services;
using System.Runtime.CompilerServices;

namespace TechnicalAxos_MiguelCastaneda.ViewModels
{
    public class MainViewModel: INotifyPropertyChanged
    {
        private readonly IAppInfoService _appInfo;
        private readonly ICountryService _countries;
        private readonly IPhotoPickerService _photoPicker;

        public MainViewModel()
        {
        }

        public MainViewModel(IAppInfoService appInfo, ICountryService countries, IPhotoPickerService photoPicker)
        {
            _appInfo = appInfo;
            _countries = countries;
            _photoPicker = photoPicker;

            // Default remote image
            ImageSourcePath = "https://random.dog/af70ad75-24af-4518-bf03-fec4a997004c.jpg";

            LoadCountriesCommand = new AsyncCommand(LoadCountriesAsync);
            PickPhotoCommand = new AsyncCommand(PickPhotoAsync);
        }




        private string _packageId = string.Empty;
        public string PackageId
        {
            get => _packageId;
            set { if (_packageId != value) { _packageId = value; OnPropertyChanged(); } }
        }

        private string _imageSourcePath = string.Empty; // URL or file path
        public string ImageSourcePath
        {
            get => _imageSourcePath;
            set { if (_imageSourcePath != value) { _imageSourcePath = value; OnPropertyChanged(); } }
        }
        public ObservableCollection<Country> Countries { get; } = new();

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set { if (_isBusy != value) { _isBusy = value; OnPropertyChanged(); } }
        }
        public ICommand LoadCountriesCommand { get; }
        public ICommand PickPhotoCommand { get; }

        public Task InitializeAsync()
        {
            PackageId = _appInfo.GetPackageIdentifier();
            return Task.CompletedTask;
        }

        public async Task LoadCountriesAsync()
        {
            if (IsBusy) return;
            IsBusy = true;

            try
            {
                Countries.Clear();

                // Call the service to get all countries
                var all = await _countries.GetAllAsync();

                // Add each country to the ObservableCollection
                foreach (var c in all)
                {
                    Countries.Add(c);
                }
            }
            catch (Exception ex)
            {
                // Log error or show an alert
                Debug.WriteLine($"Error loading countries: {ex.Message}");
                await Application.Current.MainPage.DisplayAlert("Error", "Failed to load countries.", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task PickPhotoAsync()
        {
            try
            {
                var photoPath = await _photoPicker.PickPhotoAsync();
                if (!string.IsNullOrEmpty(photoPath))
                {
                    ImageSourcePath = photoPath;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error picking photo: {ex.Message}");
                await Application.Current.MainPage.DisplayAlert("Error", "Failed to pick photo.", "OK");
            }
        }

        #region INotifyPropertyChanged Implementation
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return false;

            backingStore = value;
            OnPropertyChanged(propertyName);
            return true;
        }
        #endregion

    }

    public class AsyncCommand : ICommand
    {
        private readonly Func<Task> _execute;
        private readonly Func<bool>? _canExecute;
        private bool _isExecuting;
        public AsyncCommand(Func<Task> execute, Func<bool>? canExecute = null)
        {
            _execute = execute; _canExecute = canExecute;
        }
        public bool CanExecute(object? parameter) => !_isExecuting &&  (_canExecute?.Invoke() ?? true);
        public event EventHandler? CanExecuteChanged;
        public async void Execute(object? parameter)
        {
            if (!CanExecute(parameter)) return;
            _isExecuting = true; RaiseCanExecuteChanged();
            try { await _execute(); }
            finally { _isExecuting = false; RaiseCanExecuteChanged(); }
        }
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
