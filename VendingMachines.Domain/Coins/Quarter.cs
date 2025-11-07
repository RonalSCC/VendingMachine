namespace VendingMachines.Domain.Coins;

public record Quarter : Coin
{
    public override int Value => 25;
}