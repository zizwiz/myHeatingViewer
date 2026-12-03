using System.Collections.Generic;
using myHeatingViewer.Models;


namespace myHeatingViewer.Services
{
    public class DataStore
        {
            public List<ElectricityRecord>
                Electricity
            {
                get;
                set;
            }

            public List<TemperatureRecord>
                Gallery
            {
                get;
                set;
            }

            public List<TemperatureRecord>
                Middle
            {
                get;
                set;
            }

            public List<TemperatureRecord>
                Outside
            {
                get;
                set;
            }

            public List<TemperatureRecord>
                Sanctuary
            {
                get;
                set;
            }

            public List<TemperatureRecord>
                Thermostat
            {
                get;
                set;
            }

            public List<HeatmiserRecord>
                Heatmiser
            {
                get;
                set;
            }

            public DataStore()
            {
                Electricity =
                    new List<ElectricityRecord>();

                Gallery =
                    new List<TemperatureRecord>();

                Middle =
                    new List<TemperatureRecord>();

                Outside =
                    new List<TemperatureRecord>();

                Sanctuary =
                    new List<TemperatureRecord>();

                Thermostat =
                    new List<TemperatureRecord>();

                Heatmiser =
                    new List<HeatmiserRecord>();
            }
        }
    }