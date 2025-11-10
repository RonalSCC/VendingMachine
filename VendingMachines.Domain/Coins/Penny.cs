namespace VendingMachines.Domain.Coins;

public record Penny : Coin
{
    public override decimal Value => new(0.01);
}