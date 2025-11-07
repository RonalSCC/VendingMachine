namespace VendingMachines.Domain.Coins;

public record Dime : Coin
{
    public override int Value => 10;
}