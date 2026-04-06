using Android.Content;
using Android.Hardware;
using assessment2526.Services;

namespace assessment2526.Platforms.Android;

public class StepSensorImplementation : Java.Lang.Object, ISensorEventListener
{
    private readonly StepCounterService _service;
    private SensorManager? _sensorManager;

    public StepSensorImplementation(StepCounterService service)
    {
        _service = service;
    }

    public void Start()
    {        _sensorManager = (SensorManager)Microsoft.Maui.ApplicationModel.Platform.CurrentActivity.GetSystemService(Context.SensorService);

        var stepSensor = _sensorManager?.GetDefaultSensor(SensorType.StepCounter);

        if (stepSensor != null)
        {
            _sensorManager?.RegisterListener(this, stepSensor, SensorDelay.Ui);
        }
    }

    public void Stop()
    {
        _sensorManager?.UnregisterListener(this);
    }

    public void OnSensorChanged(SensorEvent? e)
    {
        if (e?.Values != null && e.Values.Count > 0)
        {
            int rawSteps = (int)e.Values[0];

            _service.UpdateRawSteps(rawSteps);
        }
    }

    public void OnAccuracyChanged(Sensor? sensor, SensorStatus accuracy)
    {
    }
}