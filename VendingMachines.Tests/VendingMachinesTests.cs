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
    public void Cuando_LaMaquinaRecibeMonedaDePenny_Debe_ArrojaArgumentException()
    {
        var vendingMachine = new VendingMachine();

        var action = () => vendingMachine.InsertCoin(new Penny());

        action.Should().ThrowExactly<ArgumentException>().WithMessage("Solo monedas de Nickel, Dime y Quarter");
    }
}

public class VendingMachine
{
    public readonly string Screen = "Insert Coin";

    public void InsertCoin(Penny penny)
    {
        throw new ArgumentException("Solo monedas de Nickel, Dime y Quarter");
    }
}

public record Penny
{
}