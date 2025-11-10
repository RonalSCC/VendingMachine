namespace VendingMachines.Domain.Coins;

public record Dime : Coin
{
    public override double Value => 0.10;
}