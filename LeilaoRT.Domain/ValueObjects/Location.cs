namespace LeilaoRT.Domain.ValueObjects
{
    public class Location
    {
        public int Id { get; set; }
        public string StateCode { get; set; } = string.Empty;
        public string CityName { get; set; } = string.Empty;

        public Location() { }

        public Location (string stateCode, string cityName)
        {
            StateCode = stateCode;
            CityName = cityName;
        }
    }
}
