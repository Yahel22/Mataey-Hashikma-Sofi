namespace ModelsMH
{
    public class City
    {
       int CityID;
        string CityName;
        public City(int cityID, string cityName)
        {
            this.CityID = cityID;
            this.CityName = cityName;
        }
        public int GetCityID()
        { return CityID; }
        public void SetCityID(int cityID)
        { CityID = cityID; }
        public string GetCityName()
        { return CityName; }
        public void SetCityName(string cityName)
        { CityName = cityName; }

    }
}
