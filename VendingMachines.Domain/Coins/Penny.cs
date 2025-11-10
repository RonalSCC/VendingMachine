namespace VendingMachines.Domain.Coins;

public record Penny : Coin
{
    public override double Value => 0.01;
}