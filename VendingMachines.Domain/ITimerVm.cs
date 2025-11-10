namespace VendingMachines.Domain;

public interface ITimerVm
{
    public void Schedule(TimeSpan delay, Action callback);
}