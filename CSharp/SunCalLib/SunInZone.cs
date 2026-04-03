using Crestron.SimplSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunCalLib
{
    public class SunInZone
    {
        private Action<string> logger = Console.WriteLine;

        public Location AssignedLocation { get; private set; }

        public double AzimuthLowValue { get; private set; } = 0;
        public double AzimuthHighValue { get; private set; } = 360;
        public double AltitudeLowValue { get; private set; } = 0;
        public double AltitudeHighValue { get; private set; } = 90;

        public bool ZoneActive { get; private set; } = false;
        public event EventHandler ZoneActiveChanged;

        public SunInZone(Location location, Action<string> logger = null)
        {
            if (!(logger is null))
                this.logger = logger;

            AssignedLocation = location; 
            AssignedLocation.SunPositionChanged += AssignedLocation_SunPositionChanged;
        }

        private void AssignedLocation_SunPositionChanged(object sender, EventArgs e)
        {
            var altitude = AssignedLocation.Altitude;
            var azimuth = AssignedLocation.Azimuth;

            bool inZone =  altitude >= AltitudeLowValue 
                        && altitude <= AltitudeHighValue
                        && azimuth >= AzimuthLowValue 
                        && azimuth <= AzimuthHighValue;
            if (ZoneActive != inZone)
            {
                ZoneActive = inZone;
                ZoneActiveChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public void SetAzimuthZone(double lowValue, double highValue)
        {
            if(lowValue > highValue)
            {
                logger?.Invoke("SunCalLib - SunInZone - SetAzimuthZone - Low value cannot be higher than high value. Please provide valid values.");
                return;
            }
            if (lowValue < 0 || lowValue > 360)
            {
                logger?.Invoke("SunCalLib - SunInZone - SetAzimuthZone - Low value must be between 0 and 360 degrees. Please provide valid values.");
                return;
            }
            if(highValue < 0 || highValue > 360)
            {
                logger?.Invoke("SunCalLib - SunInZone - SetAzimuthZone - High value must be between 0 and 360 degrees. Please provide valid values.");
                return;
            }

            AzimuthLowValue = lowValue;
            AzimuthHighValue = highValue;
        }

        public void SetAltitudeZone(double lowValue, double highValue)
        {
            if (lowValue > highValue)
            {
                logger?.Invoke("SunCalLib - SunInZone - SetAltitudeZone - Low value cannot be higher than high value. Please provide valid values.");
                return;
            }
            if (lowValue < 0 || lowValue > 90)
            {
                logger?.Invoke("SunCalLib - SunInZone - SetAltitudeZone - Low value must be between 0 and 90 degrees. Please provide valid values.");
                return;
            }
            if (highValue < 0 || highValue > 90)
            {
                logger?.Invoke("SunCalLib - SunInZone - SetAltitudeZone - High value must be between 0 and 90 degrees. Please provide valid values.");
                return;
            }

            AltitudeLowValue = lowValue;
            AltitudeHighValue = highValue;
        }


    }
}
