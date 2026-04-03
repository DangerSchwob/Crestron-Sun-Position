using Crestron.SimplSharp;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunCalLib
{
    public class LocationSP
    {
        public Action<string> Logger { get; set; } = ErrorLog.Error;

        private Location location;

        public string Azimuth => location?.Azimuth?.ToString("F" + decimalPlaces, numberFormatInfo) ?? string.Empty;
        public string Altitude => location?.Altitude?.ToString("F" + decimalPlaces, numberFormatInfo) ?? string.Empty;

        public event EventHandler SunPositionChanged;


        private ushort decimalPlaces = 0;
        private NumberFormatInfo numberFormatInfo = new NumberFormatInfo();

        public LocationSP(){ }

        public void Init(string name, string latitude, string longitude, ushort sunPositionCalculationInterval, string numberDecimalSeparator, ushort decimalPlaces)
        {
            if (!double.TryParse(latitude, NumberStyles.Any, CultureInfo.InvariantCulture, out double latValue)
                || !double.TryParse(longitude, NumberStyles.Any, CultureInfo.InvariantCulture, out double lngValue))
            {
                Logger?.Invoke("SunCalLib - LocationSP - Init - Invalid latitude or longitude format. Please provide valid numeric values.");
                return;
            }

            location = new Location(name, latValue, lngValue, Logger);

            location.SunPositionChanged += (s, e) => SunPositionChanged?.Invoke(this, EventArgs.Empty);


            if (sunPositionCalculationInterval > 0)
                location.SunPositionCalculationInterval = TimeSpan.FromSeconds(sunPositionCalculationInterval);



            numberFormatInfo.NumberDecimalSeparator = numberDecimalSeparator;
            this.decimalPlaces = decimalPlaces;
        }

        public void StartSunPositionUpdates()
        {
            location?.StartSunPositionUpdates();
        }

        public void StopSunPositionUpdates()
        {
            location?.StopSunPositionUpdates();
        }

        public void GetSunPosition() => location?.GetSunPosition();

    }
}
