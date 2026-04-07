using Android.Hardware;
using Android.Content;
using assessment2526.Services;

namespace assessment2526.Platforms.Android;

public class StepSensorImplementation : Java.Lang.Object, ISensorEventListener
{
    private readonly SensorManager _sensorManager;
    private readonly StepCounterService _stepService;
    private float _lastAccel = 0;
    private float _currentAccel = 0;
    private float _accelMagnitude = 0;

    public StepSensorImplementation(StepCounterService stepService)
    {
        _stepService = stepService;
        _sensorManager = (SensorManager)Microsoft.Maui.ApplicationModel.Platform.CurrentActivity.GetSystemService(Context.SensorService);
    }

    public void Start()
    {
        var accelerometer = _sensorManager.GetDefaultSensor(SensorType.Accelerometer);
        if (accelerometer != null)
        {
            _sensorManager.RegisterListener(this, accelerometer, SensorDelay.Ui);
        }
    }

    public void OnSensorChanged(SensorEvent e)
    {
        if (e.Sensor.Type == SensorType.Accelerometer)
        {
            float x = e.Values[0];
            float y = e.Values[1];
            float z = e.Values[2];

            _lastAccel = _currentAccel;
            _currentAccel = (float)Math.Sqrt(x * x + y * y + z * z);
            float delta = _currentAccel - _lastAccel;
            _accelMagnitude = _accelMagnitude * 0.9f + delta;

            // This threshold determines how hard you have to "shake"
            if (_accelMagnitude > 12)
            {
                _stepService.AddManualStep();
            }
        }
    }

    public void OnAccuracyChanged(Sensor sensor, SensorStatus accuracy) { }
}