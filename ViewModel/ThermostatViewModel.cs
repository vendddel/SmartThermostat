using System;
using System.Collections.Generic;
using System.Text;

namespace SmartThermostat.ViewModel
{
    public class ThermostatViewModel
    {
        private string _deviceName;
        private double _targetTemperature;
        private bool _isManualMode;

        public string DeviceName
        {
            get { return _deviceName; }
            set { _deviceName = value; }
        }

        public double TargetTemperature
        {
            get { return _targetTemperature; }
            set { _targetTemperature = value; }
        }

        public bool IsManualMode
        {
            get { return _isManualMode; }
            set { _isManualMode = value; }
        }

        public ThermostatViewModel()
        {
            _deviceName = "HomeTherm 200";
            _targetTemperature = 22;
            _isManualMode = false;
        }
    }
}
