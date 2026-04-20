using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Automation;
using WeatherApp.Modell;
using WeatherApp.ViewModell.command;
using WeatherApp.ViewModell.Helpers;

namespace WeatherApp.ViewModell
{
    public class WeatherVM : INotifyPropertyChanged

    {

        private string _QueryForCityName;
        public string QueryForCityName {
            get {
                return _QueryForCityName;
            }
            set {
                _QueryForCityName = value; OnPropertyChanged("QueryForCityName");
            }
        }

        private CurrentCondition currentcondition;
        public CurrentCondition CurrentCondition
        {
            get
            {
                return currentcondition;
            }
            set
            {
                currentcondition = value; OnPropertyChanged("currentcondition");

            }
        }

        private City _selectedCity;
        public City SelectedCity
        {
            get
            {
                return _selectedCity;
            }
            set
            {
                _selectedCity = value; OnPropertyChanged("SelectedCity");
                GetCurrentConditions();
            }
        }

        public SearchCommand  SearchCommand { get; set; }

        public WeatherVM() {

            if (DesignerProperties.GetIsInDesignMode(new System.Windows.DependencyObject())) {
                SelectedCity = new City
                {
                    LocalizedName = "Kabul"
                };

                CurrentCondition = new CurrentCondition
                {
                    WeatherText = "Sunny",
                    Temperature = new Temperature
                    {
                        Metric = new Units
                        {
                            Value = "23"
                        }
                    }
                };
            }

                SearchCommand = new SearchCommand(this);
            Cities = new ObservableCollection<City>();


        }

        public ObservableCollection<City> Cities { get; set; }

        private async Task GetCurrentConditions()
        { 
            
            _QueryForCityName = string.Empty;
            Cities.Clear();
            CurrentCondition = await WeatherHelper.GetCurrentCondition(SelectedCity.Key);
        }

        public async Task MakeQuery(){

            var cities = await WeatherHelper.GetCities(_QueryForCityName);
            Cities.Clear();

            foreach (var city in cities) { 
                Cities.Add(city);
            }
        }       

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged(string CityName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(CityName));
        }
    }
}
