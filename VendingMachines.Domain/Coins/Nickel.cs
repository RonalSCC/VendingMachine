namespace VendingMachines.Domain.Coins;

public record Nickel : Coin
{
    public override int Value => 5;
}