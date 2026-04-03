using SunCalcNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SunCalLib
{
    public class Location : IDisposable
    {
        private Action<string> logger = Console.WriteLine;

        public string Name { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public TimeSpan? SunPositionCalculationInterval { get; set; } = new TimeSpan(0, 0, 0);

        public event EventHandler SunPositionChanged;

        public double? Azimuth { get; private set; }
        public double? Altitude { get; private set; }

        private Timer sunPositionTimer;

        public Location(string name, double? latitude, double? longitude, Action<string> logger = null)
        {
            if (!(logger is null))
                this.logger = logger;

            Name = name;
            Latitude = latitude;
            Longitude = longitude;

            LocationsManager.AddLocation(name, this);
        }

        public void Dispose()
        {
            StopSunPositionUpdates();
            LocationsManager.RemoveLocation(Name);
        }

        public (double? Azimuth, double? Altitude) GetSunPosition()
        {
            if (Latitude == null || Longitude == null)
                return (null, null);

            var sunPosition = SunCalc.GetSunPosition(DateTime.Now, Latitude.Value, Longitude.Value);
            Azimuth = sunPosition.Azimuth * (180 / Math.PI) + 180;
            Altitude = sunPosition.Altitude * (180 / Math.PI);
            SunPositionChanged?.Invoke(this, EventArgs.Empty);

            return (Azimuth, Altitude);
        }

        public void StartSunPositionUpdates()
        {
            if (SunPositionCalculationInterval == null || SunPositionCalculationInterval.Value.TotalMilliseconds <= 0)
            {
                logger?.Invoke("SunCalLib - Location - StartSunPositionUpdates - Invalid sun position calculation interval. Please provide a valid interval greater than 0.");
                return;
            }

            if (!(sunPositionTimer is null))
                StopSunPositionUpdates();

            sunPositionTimer = new Timer(_ => GetSunPosition(), null, TimeSpan.Zero, SunPositionCalculationInterval.Value);
        }

        public void StopSunPositionUpdates()
        {
            sunPositionTimer?.Change(Timeout.Infinite, Timeout.Infinite);
            sunPositionTimer?.Dispose();
            sunPositionTimer = null;
        }
    }
}
