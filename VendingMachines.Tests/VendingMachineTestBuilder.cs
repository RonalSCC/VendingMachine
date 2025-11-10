using VendingMachines.Domain;
using VendingMachines.Domain.Coins;

namespace VendingMachines.Tests;

public class VendingMachineTestBuilder
{
    private readonly VendingMachine _vendingMachine;
    private TimerFake TimerVm => new();

    public VendingMachineTestBuilder()
    {
        _vendingMachine = new VendingMachine(TimerVm);
    }
    public VendingMachineTestBuilder WithNickels(int count)
    {
        Repeat(count, () => _vendingMachine.InsertCoin(new Nickel()));
        return this;
    }
    public VendingMachineTestBuilder WithDimes(int count)
    {
        Repeat(count, () => _vendingMachine.InsertCoin(new Dime()));
        return this;
    }

    public VendingMachineTestBuilder WithQuarters(int count)
    {
        Repeat(count, () => _vendingMachine.InsertCoin(new Quarter()));
        return this;
    }

    private void Repeat(int limit, Action action)
    {
        for (int i = 0; i < limit; i++)
        {
            action();
        }
    }

    public VendingMachine Build() => _vendingMachine;
    public (VendingMachine VendingMachine, TimerFake Timer) BuildWithTimer() => new(_vendingMachine, TimerVm);

}