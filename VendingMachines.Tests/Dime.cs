namespace VendingMachines.Tests;

public record Dime : Coin
{
    public override int Value => 10;
}