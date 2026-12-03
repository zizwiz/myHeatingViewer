using System.Collections.Generic;
using myHeatingViewer.Models;


namespace myHeatingViewer.Services
{
    public class DataStore
    {
        public List<ElectricityRecord> Electricity
        {
            get;
            set;
        }

        public List<TemperatureRecord> Temperatures
        {
            get;
            set;
        }

        public List<HeatmiserRecord> Heatmiser
        {
            get;
            set;
        }

        public DataStore()
        {
            Electricity = new List<ElectricityRecord>();

            Temperatures = new List<TemperatureRecord>();

            Heatmiser = new List<HeatmiserRecord>();
        }
    }
}