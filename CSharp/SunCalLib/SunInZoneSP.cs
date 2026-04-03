using Crestron.SimplSharp;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunCalLib
{
    public class SunInZoneSP
    {
        private SunInZone sunInZone;

        public Action<string> Logger { get; set; } = ErrorLog.Error;

        public ushort ZoneActive => (sunInZone?.ZoneActive ?? false)?(ushort)1:(ushort)0;

        public ushort InstanceReady => !(sunInZone is null) ? (ushort)1 : (ushort)0;

        public event EventHandler ZoneActiveChanged;

        public SunInZoneSP() { }

        public void Init(string locationName)
        {
            Task.Run(() => {
                for(int counter = 0; counter < 60; counter++)
                {
                    Location location = LocationsManager.GetLocation(locationName);

                    if (location is null)
                        Task.Delay(1000).Wait();
                    else
                    {
                        
                        sunInZone = new SunInZone(location, Logger);
                        sunInZone.ZoneActiveChanged += (s, e) => ZoneActiveChanged?.Invoke(this, EventArgs.Empty);

                        return;
                    }
                }
                Logger?.Invoke($"SunCalLib - SunInZoneSP - Init - Failed to initialize SunInZoneSP for location '{locationName}' after 60 seconds. Please ensure the location with this name is added.");
            });
        }

        public void SetAzimuthZone(ushort lowValue, ushort highValue)
        {
            if (sunInZone is null)
            {
                Logger?.Invoke("SunCalLib - SunInZoneSP - SetAzimuthZone - SunInZoneSP is not initialized. Please initialize it before setting the azimuth zone.");
                return;
            }

            sunInZone.SetAzimuthZone(lowValue, highValue);
        }

        public void SetAltitudeZone(ushort lowValue, ushort highValue)
        {
            if (sunInZone is null)
            {
                Logger?.Invoke("SunCalLib - SunInZoneSP - SetAltitudeZone - SunInZoneSP is not initialized. Please initialize it before setting the altitude zone.");
                return;
            }

            sunInZone.SetAltitudeZone(lowValue, highValue);
        }


    }
}
