using Crestron.SimplSharp;
using Independentsoft.Exchange;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SunCalLib
{
    internal static class LocationsManager
    {
        private static readonly Dictionary<string, Location> locations = new Dictionary<string, Location>();
        private static readonly Mutex locationMutex = new Mutex();

        public static void AddLocation(string name, Location location)
        {
            locationMutex.WaitOne();
            try
            {
                if (locations.ContainsKey(name))
                {
                    ErrorLog.Error($"SunCalLib - Locations - AddLocation - Location '{name}' already exists. Unable to add it a second time");
                    return;
                }
                locations.Add(name, location);
            }
            finally
            {
                locationMutex.ReleaseMutex();
            }
        }

        public static void RemoveLocation(string name)
        {
            locationMutex.WaitOne();
            try
            {
                if (!locations.ContainsKey(name))
                    return;
                locations.Remove(name);
            }
            finally
            {
                locationMutex.ReleaseMutex();
            }
        }

        public static Location GetLocation(string name)
        {
            locationMutex.WaitOne();
            try
            {
                if (!locations.ContainsKey(name))
                    return null;

                return locations[name];
            }
            finally
            {
                locationMutex.ReleaseMutex();
            }
        }
    }
}
