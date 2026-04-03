using SunCalLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunCal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TestingStandardClasses();
            //TestingCrestronSPClasses();


            Console.ReadLine();
        }

        static void TestingCrestronSPClasses()
        {
            var munich = new LocationSP();
            munich.Logger = message => Console.WriteLine($"[Munich] {message}");
            munich.Init("Munich", "48.1351", "11.5820", 10, ".", 2);
            munich.SunPositionChanged += (sender, e) =>
            {
                Console.WriteLine($"Munich - Azimuth: {munich.Azimuth}, Altitude: {munich.Altitude}");
            };

            var munichSunZone = new SunInZoneSP();
            munichSunZone.Logger = message => Console.WriteLine($"[Munich Sun Zone] {message}");
            munichSunZone.Init("Munich");
            munichSunZone.SetAzimuthZone(100, 290);
            munichSunZone.SetAltitudeZone(10, 50);

            munichSunZone.ZoneActiveChanged += (sender, e) =>
            {
                Console.WriteLine($"Munich Sun Zone Active: {munichSunZone.ZoneActive}");
            };

            munich.StartSunPositionUpdates();

            //--------------------------------------------------------------------------------

            var newYork = new LocationSP();
            newYork.Logger = message => Console.WriteLine($"[New York] {message}");
            newYork.Init("New York", "40.7128", "-74.0060", 10, ".", 2);
            newYork.SunPositionChanged += (sender, e) =>
            {
                Console.WriteLine($"New York - Azimuth: {newYork.Azimuth}, Altitude: {newYork.Altitude}");
            };

            var newYorkSunZone = new SunInZoneSP();
            newYorkSunZone.Logger = message => Console.WriteLine($"[New York Sun Zone] {message}");
            newYorkSunZone.Init("New York");
            newYorkSunZone.SetAzimuthZone(100, 290);
            newYorkSunZone.SetAltitudeZone(10, 50);
            newYorkSunZone.ZoneActiveChanged += (sender, e) =>
            {
                Console.WriteLine($"New York Sun Zone Active: {newYorkSunZone.ZoneActive}");
            };

            newYork.StartSunPositionUpdates();

            //--------------------------------------------------------------------------------

            var tokio = new LocationSP();
            tokio.Logger = message => Console.WriteLine($"[Tokio] {message}");
            tokio.Init("Tokio", "35.76472", "140.38639", 10, ".", 2);
            tokio.SunPositionChanged += (sender, e) =>
            {
                Console.WriteLine($"Tokio - Azimuth: {tokio.Azimuth}, Altitude: {tokio.Altitude}");
            };

            var tokioSunZone = new SunInZoneSP();
            tokioSunZone.Logger = message => Console.WriteLine($"[Tokio Sun Zone] {message}");
            tokioSunZone.Init("Tokio");
            tokioSunZone.SetAzimuthZone(10, 290);
            tokioSunZone.SetAltitudeZone(10, 50);
            tokioSunZone.ZoneActiveChanged += (sender, e) =>
            {
                Console.WriteLine($"Tokio Sun Zone Active: {tokioSunZone.ZoneActive}");
            };

            tokio.StartSunPositionUpdates();
        }

        static void TestingStandardClasses()
        { 
            var munich = new Location("Munich", 48.1351, 11.5820, message => Console.WriteLine($"[Munich] {message}"));
            munich.SunPositionChanged += (sender, e) =>
            {
                Console.WriteLine($"Munich - Azimuth: {munich.Azimuth}, Altitude: {munich.Altitude}");
            };

            var munichSunZone = new SunInZone(munich, message => Console.WriteLine($"[Munich Sun Zone] {message}"));
            munichSunZone.SetAzimuthZone(100, 290);
            munichSunZone.SetAltitudeZone(10, 50);
            munichSunZone.ZoneActiveChanged += (sender, e) =>
            {
                Console.WriteLine($"Munich Sun Zone Active: {munichSunZone.ZoneActive}");
            };

            munich.SunPositionCalculationInterval = new TimeSpan(0, 0, 10); // Update every 10 seconds
            munich.StartSunPositionUpdates();

            //--------------------------------------------------------------------------------

            var newYork = new Location("New York", 40.7128, -74.0060, message => Console.WriteLine($"[New York] {message}"));
            newYork.SunPositionChanged += (sender, e) =>
            {
                Console.WriteLine($"New York - Azimuth: {newYork.Azimuth}, Altitude: {newYork.Altitude}");
            };

            var newYorkSunZone = new SunInZone(newYork, message => Console.WriteLine($"[New York Sun Zone] {message}"));
            newYorkSunZone.SetAzimuthZone(100, 290);
            newYorkSunZone.SetAltitudeZone(10, 50);
            newYorkSunZone.ZoneActiveChanged += (sender, e) =>
            {
                Console.WriteLine($"New York Sun Zone Active: {newYorkSunZone.ZoneActive}");
            };

            newYork.SunPositionCalculationInterval = new TimeSpan(0, 0, 10); // Update every 10 seconds
            newYork.StartSunPositionUpdates();

            //--------------------------------------------------------------------------------

            var tokio = new Location("Tokio", 35.76472, 140.38639, message => Console.WriteLine($"[Tokio] {message}"));
            tokio.SunPositionChanged += (sender, e) =>
            {
                Console.WriteLine($"Tokio - Azimuth: {tokio.Azimuth}, Altitude: {tokio.Altitude}");
            };

            var tokioSunZone = new SunInZone(tokio, message => Console.WriteLine($"[Tokio Sun Zone] {message}"));
            tokioSunZone.SetAzimuthZone(100, 290);
            tokioSunZone.SetAltitudeZone(10, 50);
            tokioSunZone.ZoneActiveChanged += (sender, e) =>
            {
                Console.WriteLine($"Tokio Sun Zone Active: {tokioSunZone.ZoneActive}");
            };

            tokio.SunPositionCalculationInterval = new TimeSpan(0, 0, 10); // Update every 10 seconds
            tokio.StartSunPositionUpdates();
        }
    }
}
