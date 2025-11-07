using AwesomeAssertions;

namespace VendingMachines.Tests;

public class VendingMachinesTests
{
    [Fact]
    public void Cuando_LaMaquinaInicia_Debe_DecirInsertCoin()
    {
        var vendingMachine = new VendingMachine();

        vendingMachine.Screen.Should().Be("Insert Coin");
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeMonedaDePenny_Debe_EstarEnLaBandejaDeRetorno()
    {
        var vendingMachine = new VendingMachine();

        vendingMachine.InsertCoin(new Penny());

        vendingMachine.HasInCoinReturn(new Penny()).Should().BeTrue();
    }
 
}

public class VendingMachine
{
    public readonly string Screen = "Insert Coin";

    public void InsertCoin(Penny penny)
    {
        throw new ArgumentException("Solo monedas de Nickel, Dime y Quarter");
    }

    public bool HasInCoinReturn(Penny penny)
    {
        return true;
    }
}

public record Penny
{
}