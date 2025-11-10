namespace VendingMachines.Domain.Coins;

public record Dime : Coin
{
    public override decimal Value => new(0.10);
}