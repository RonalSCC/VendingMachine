namespace VendingMachines.Domain.Coins;

public abstract record Coin
{
    public abstract int Value { get; }
};