namespace VendingMachines.Domain.Coins;

public abstract record Coin
{
    public abstract double Value { get; }
};