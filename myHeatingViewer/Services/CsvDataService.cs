using myHeatingViewer.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace myHeatingViewer.Services
{
    public class CsvDataService
    {
        private readonly TimeZoneInfo _ukTimeZone;

        private DataStore _dataStore;

        public CsvDataService()
        {
            _ukTimeZone =
                TimeZoneInfo.FindSystemTimeZoneById(
                    "GMT Standard Time");

            _dataStore =
                new DataStore();
        }

        #region Load Entire Data Store

        public void LoadDataStore(string dataFolder)
        {
            _dataStore = new DataStore();

            LoadElectricityFile(dataFolder);

            LoadTemperatureFile(
                dataFolder,
                "Gallery.csv",
                "Gallery");

            LoadTemperatureFile(
                dataFolder,
                "Middle.csv",
                "Middle");

            LoadTemperatureFile(
                dataFolder,
                "Outside.csv",
                "Outside");

            LoadTemperatureFile(
                dataFolder,
                "Sanctuary.csv",
                "Sanctuary");

            LoadTemperatureFile(
                dataFolder,
                "Thermostat.csv",
                "Thermostat");

            LoadHeatmiserFile(dataFolder);
        }

        #endregion

        #region Years Months Days

        //helper to simplify GetAvailableYears etc?
        private IEnumerable<TemperatureRecord> ThermostatRecords
        {
            get
            {
                return _dataStore.Temperatures
                    .Where(x =>
                        x.Source == "Thermostat");
            }
        }

        public List<int> GetAvailableYears()
        {
            return ThermostatRecords
                .Select(x => x.Timestamp.Year)
                .Distinct()
                .OrderBy(x => x)
                .ToList();
        }


        public List<string> GetAvailableMonths(
            int year)
        {
            return ThermostatRecords
                .Where(x =>
                    x.Timestamp.Year == year)
                .Select(x =>
                    x.Timestamp.ToString("MMMM"))
                .Distinct()
                .ToList();
        }

        public List<int> GetAvailableDays(
            int year,
            int month)
        {
            return ThermostatRecords
                .Where(x =>
                    x.Timestamp.Year == year &&
                    x.Timestamp.Month == month)
                .Select(x =>
                    x.Timestamp.Day)
                .Distinct()
                .OrderBy(x => x)
                .ToList();
        }

        #endregion

        #region Available Datasets

        public List<string> GetAvailableDataSets(DateTime day)
        {
            List<string> result = new List<string>();

            var sensors =
                 _dataStore.Temperatures
                     .Where(x =>
                         x.Timestamp.Date ==
                         day.Date)
                     .Select(x =>
                         x.Source)
                     .Distinct()
                     .OrderBy(x => x);

            result.AddRange(sensors);

            if (_dataStore.Electricity.Any(x => x.Timestamp.Date == day.Date))
            {
                result.Add("Electricity");
            }

            if (_dataStore.Heatmiser.Any(x => x.Timestamp.Date == day.Date))
            {
                result.Add("Heatmiser");
            }

            return result;
        }

        #endregion

        #region Data Retrieval

        public List<ElectricityRecord>
            GetElectricityForDay(
                DateTime day)
        {
            return _dataStore.Electricity
                .Where(x =>
                    x.Timestamp.Date ==
                    day.Date)
                .ToList();
        }

        public List<TemperatureRecord> GetTemperatureForDay(string sensor, DateTime day)
        {
            return _dataStore.Temperatures
                .Where(x =>
                    x.Source == sensor &&
                    x.Timestamp.Date == day.Date)
                .ToList();
        }

        public List<HeatmiserRecord>
            GetHeatmiserForDay(
                DateTime day)
        {
            return _dataStore.Heatmiser
                .Where(x =>
                    x.Timestamp.Date ==
                    day.Date)
                .ToList();
        }

        #endregion

        #region Electricity

        private void LoadElectricityFile(
            string folder)
        {
            string file =
                Path.Combine(
                    folder,
                    "ChurchE.csv");

            if (!File.Exists(file))
                return;

            foreach (string line in
                File.ReadLines(file).Skip(1))
            {
                string[] parts =
                    line.Split(',');

                if (parts.Length < 3)
                    continue;

                DateTime utc;

                if (!DateTime.TryParse(
                    parts[2],
                    null,
                    DateTimeStyles.RoundtripKind,
                    out utc))
                {
                    continue;
                }

                double kwh;

                if (!double.TryParse(
                    parts[1],
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out kwh))
                {
                    continue;
                }

                _dataStore.Electricity.Add(
                    new ElectricityRecord
                    {
                        Timestamp =
                            TimeZoneInfo
                                .ConvertTimeFromUtc(
                                    utc,
                                    _ukTimeZone),

                        KWh = kwh
                    });
            }
        }

        #endregion

        #region Temperature

        private void LoadTemperatureFile(string folder, string fileName, string source)
        {
            string file = Path.Combine(folder, fileName);

            if (!File.Exists(file))
                return;

            foreach (string line in
                File.ReadLines(file).Skip(1))
            {
                string[] parts =
                    line.Split(',');

                if (parts.Length < 4)
                    continue;

                DateTime timestamp;

                if (!DateTime.TryParseExact(
                        parts[0] + " " + parts[1],
                        "MM/dd/yyyy HH:mm:ss",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out timestamp))
                {
                    continue;
                }

                double temperature;
                double humidity;

                if (!double.TryParse(
                    parts[2],
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out temperature))
                {
                    continue;
                }

                if (!double.TryParse(
                    parts[3],
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out humidity))
                {
                    continue;
                }

                _dataStore.Temperatures.Add(
                    new TemperatureRecord
                    {
                        Timestamp = timestamp,
                        Temperature = temperature,
                        Humidity = humidity,
                        Source = source
                    });
            }
        }

        #endregion

        #region Heatmiser

        private void LoadHeatmiserFile(string folder)
        {
            string file = Path.Combine(folder, "Heatmiser.csv");

            if (!File.Exists(file))
                return;

            foreach (string line in File.ReadLines(file).Skip(1))
            {
                string[] parts = line.Split(',');

                if (parts.Length < 6)
                    continue;

                DateTime timestamp;

                if (!DateTime.TryParseExact(
                    parts[0] + " " + parts[1],
                    "dd/MM/yyyy HH:mm",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out timestamp))
                {
                    continue;
                }

                double setTemp;
                double actualTemp;
                double churchSensor;

                int state;

                if (!double.TryParse(
                    parts[2],
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out setTemp))
                    continue;

                if (!double.TryParse(
                    parts[3],
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out actualTemp))
                    continue;

                if (!double.TryParse(
                    parts[4],
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out churchSensor))
                    continue;

                if (!int.TryParse(
                    parts[5],
                    out state))
                    continue;

                _dataStore.Heatmiser.Add(
                    new HeatmiserRecord
                    {
                        Timestamp = timestamp,
                        SetTemperature = setTemp,
                        ActualTemperature = actualTemp,
                        ChurchSensor = churchSensor,
                        State = state
                    });
            }
        }

        #endregion
    }
}