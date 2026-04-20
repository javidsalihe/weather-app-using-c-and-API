using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using WeatherApp.Modell;

namespace WeatherApp.ViewModell.Helpers
{
    public class WeatherHelper
    {
        public const string BaseUrl = "http://dataservice.accuweather.com/";
        public const string AutoCompleteEndPoint = "locations/v1/cities/autocomplete?apikey={0}&q={1}";
        public const string CurrentConditionEndpoint = "currentconditions/v1/{0}?apikey={1}";
        //YOUR_API_KEY_HERE
        // public const string ApiKey = "";



        public static async Task<List<City>> GetCities(string CityNameSuggestion) {
                
            List<City> CitiesList = new List<City>();
            string Url = BaseUrl + string.Format(AutoCompleteEndPoint, ApiKey, CityNameSuggestion);
            using (HttpClient client = new HttpClient()) { 
            
                var response = await client.GetAsync(Url);
                string JsonValue = await response.Content.ReadAsStringAsync();

                CitiesList = JsonConvert.DeserializeObject<List<City>>(JsonValue);
            }
            return CitiesList;
        }

        public static async Task<CurrentCondition> GetCurrentCondition(string CityKey) {
        
            CurrentCondition currentCondition = new CurrentCondition();
            string Url = BaseUrl + string.Format(CurrentConditionEndpoint,CityKey,ApiKey);

            using (HttpClient client = new HttpClient())
            {

                var response = await client.GetAsync(Url);
                string JsonValue = await response.Content.ReadAsStringAsync();
                currentCondition = (JsonConvert.DeserializeObject<List<CurrentCondition>>(JsonValue)).FirstOrDefault();
            }
            return currentCondition;
        
        
        }
    }
}
