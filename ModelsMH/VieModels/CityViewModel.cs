using System.Collections.Generic;

namespace ModelsMH.VieModels
{
    public class CityViewModel
    {
        public List<City> Cities { get; set; } = new List<City>();

        public int SelectedCityID { get; set; }
    }
}