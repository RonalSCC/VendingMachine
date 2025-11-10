namespace VendingMachines.Domain.Coins;

public record Quarter : Coin
{
    public override double Value => 0.25;
}