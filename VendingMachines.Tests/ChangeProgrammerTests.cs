using VendingMachines.Domain;
using VendingMachines.Domain.Programmer;

namespace VendingMachines.Tests;

public class ChangeProgrammerTests : IChangeProgrammer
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
            var nexts = _scheduledActions
                .Where(x => x.delay > _now && x.delay <= target)
                .OrderBy(x => x.delay)
                .ToList();

            if(nexts.Count == 0)
                break;
            
            foreach (var next in nexts)
            {
                _now = next.delay;
                next.action();
                _scheduledActions.Remove(next);
            }
        }

        _now = target;
    }
}