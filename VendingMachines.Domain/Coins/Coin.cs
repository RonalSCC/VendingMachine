namespace VendingMachines.Domain.Coins;

public abstract record Coin
{
    public abstract decimal Value { get; }
};