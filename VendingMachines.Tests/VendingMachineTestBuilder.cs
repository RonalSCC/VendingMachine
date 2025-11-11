using VendingMachines.Domain;
using VendingMachines.Domain.Coins;

namespace VendingMachines.Tests;

public class VendingMachineTestBuilder
{
    private VendingMachine _vendingMachine;
    private readonly ChangeProgrammerTests _timerVm = new();
    private readonly Stock _stock = new(5, 5,5); 

    public VendingMachineTestBuilder()
    {
        _vendingMachine = new VendingMachine(_stock, _timerVm);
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

    public VendingMachineTestBuilder WithStock(Stock stock)
    {
        _vendingMachine = new VendingMachine(stock, _timerVm);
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
    public (VendingMachine VendingMachine, ChangeProgrammerTests Timer) BuildWithTimer() => new(_vendingMachine, _timerVm);

}