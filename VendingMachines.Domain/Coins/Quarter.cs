namespace VendingMachines.Domain.Coins;

public record Quarter : Coin
{
    public override decimal Value => new(0.25);
}