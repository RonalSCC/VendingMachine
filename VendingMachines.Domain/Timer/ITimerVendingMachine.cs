namespace VendingMachines.Domain.Timer;

public interface ITimerVendingMachine
{
    public void Schedule(TimeSpan delay, Action callback);
}