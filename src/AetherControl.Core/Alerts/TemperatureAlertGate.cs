namespace AetherControl.Core.Alerts;

/// <summary>Edge-triggered temperature alert state with hysteresis. A missing reading (0 or NaN)
/// is not a temperature: it neither fires an alert nor re-arms one, so a sensor dropout cannot
/// produce a second alert when the reading returns. Pure so the rule is unit-tested.</summary>
public sealed class TemperatureAlertGate(double hysteresisCelsius = 5)
{
    private bool _tripped;

    /// <summary>True only on the crossing that should raise an alert. Call once per snapshot.</summary>
    public bool Update(double currentTempCelsius, double thresholdCelsius)
    {
        if (!double.IsFinite(currentTempCelsius) || currentTempCelsius <= 0)
        {
            return false;
        }

        if (!_tripped && currentTempCelsius >= thresholdCelsius)
        {
            _tripped = true;
            return true;
        }

        if (_tripped && currentTempCelsius <= thresholdCelsius - hysteresisCelsius)
        {
            _tripped = false;
        }

        return false;
    }
}
