namespace VendingMachines.Domain.Programmer;

public interface IChangeProgrammer
{
    public void Schedule(TimeSpan delay, Action callback);
}