namespace VendingMachines.Domain.Coins;

public record Nickel : Coin
{
    public override decimal Value => new(0.05);
}