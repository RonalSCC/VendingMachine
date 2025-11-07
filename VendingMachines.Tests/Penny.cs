namespace VendingMachines.Tests;

public record Penny : Coin
{
    public override int Value => 1;
}