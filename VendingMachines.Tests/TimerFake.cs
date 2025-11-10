using VendingMachines.Domain;

namespace VendingMachines.Tests;

public class TimerFake : ITimerVm
{
    private List<(TimeSpan delay, Action action)> _scheduledActions = [];
    private TimeSpan _now = TimeSpan.Zero;
    public void Schedule(TimeSpan delay, Action callback)
    {
        _scheduledActions.Add(new(delay, callback));
    }

    public void Advance(TimeSpan timeToAdvance)
    {
        var target = _now + timeToAdvance;
        
        while (true)
        {
            var next = _scheduledActions
                .Where(x => x.delay > _now && x.delay <= target)
                .OrderBy(x => x.delay)
                .FirstOrDefault();

            if (next.action == null)
                break;

            _now = next.delay;
            next.action();
            _scheduledActions.Remove(next);
        }

        _now = target;
    }
}