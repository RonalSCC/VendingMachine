namespace VendingMachines.Domain.Coins;

public record Nickel : Coin
{
    public override double Value => 0.05;
}