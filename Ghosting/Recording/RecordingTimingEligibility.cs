namespace TNRD.Zeepkist.GTR.Ghosting.Recording;

internal sealed class RecordingTimingEligibility
{
    private float _physicsInterval;
    private bool _started;
    private bool _discarded;

    public void Start(float timeScale, float physicsInterval)
    {
        if (_started)
            return;

        _started = true;
        _physicsInterval = physicsInterval;
        Observe(timeScale, physicsInterval);
    }

    public void RestrictedControlUsed()
    {
        if (_started)
            _discarded = true;
    }

    public bool Observe(float timeScale, float physicsInterval)
    {
        if (timeScale != 1f || physicsInterval != _physicsInterval)
            RestrictedControlUsed();

        return _started && !_discarded;
    }
}
