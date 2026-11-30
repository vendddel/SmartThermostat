using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartThermostat.ViewModel
{
    public class ThermostatViewModel : ViewModelBase
    {
        private string _deviceName;
        private double _targetTemperature;
        private double _currentTemperature;
        private bool _isManualMode;

        public RelayCommand NightModeCommand { get; }
        public RelayCommand VentilateCommand { get; }

        public double CurrentTemperature
        {
            get { return _currentTemperature; }
            set { _currentTemperature = value; OnPropertyChanged(nameof(CurrentTemperature)); }
        }

        public string DeviceName
        {
            get { return _deviceName; }
            set { _deviceName = value; OnPropertyChanged(nameof(DeviceName)); }
        }

        public double TargetTemperature
        {
            get { return _targetTemperature; }
            set { _targetTemperature = value; OnPropertyChanged(nameof(TargetTemperature)); }
        }

        public bool IsManualMode
        {
            get { return _isManualMode; }
            set { _isManualMode = value; OnPropertyChanged(nameof(IsManualMode)); }
        }

        public ThermostatViewModel()
        {
            _deviceName = "HomeTherm 200";
            _targetTemperature = 22;
            _currentTemperature = 19;
            _isManualMode = false;
            NightModeCommand = new RelayCommand(() => SetNightMode());
            VentilateCommand = new RelayCommand(() => Ventilate());
        }

        public void Ventilate()
        {
            CurrentTemperature -= 2;
        }
        public void SetNightMode()
        {
            TargetTemperature = 18;
            IsManualMode = false;
        }
    }
}
