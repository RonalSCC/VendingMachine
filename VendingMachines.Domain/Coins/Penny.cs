namespace VendingMachines.Domain.Coins;

public record Penny : Coin
{
    public override int Value => 1;
}