using TechnicalAxos_MiguelCastaneda.Views;
using TechnicalAxos_MiguelCastaneda.Services;
using TechnicalAxos_MiguelCastaneda.ViewModels;

namespace TechnicalAxos_MiguelCastaneda
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            //  services
            var appInfoService = new AppInfoService();
            var countryService = new RestCountriesService();
            var photoPickerService = new PhotoPickerService();

            // ViewModel
            var mainViewModel = new MainViewModel(appInfoService, countryService, photoPickerService);

            //  MainPage passing the ViewModel
            MainPage = new NavigationPage(new MainPage(mainViewModel));
        }
    }
}
