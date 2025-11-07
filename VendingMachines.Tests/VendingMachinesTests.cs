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

    [Fact]
    public void Cuando_LaMaquinaRecibeTresMonedasDePenny_NoDebe_HaberDosMonedasEnLaBandejaDeRetorno()
    {
        var vendingMachine = new VendingMachine();
        
        vendingMachine.InsertCoin(new Penny());
        vendingMachine.InsertCoin(new Penny());
        vendingMachine.InsertCoin(new Penny());

        List<Penny> penniesExpected = [new(),new()];
        
        vendingMachine.HasInCoinReturn(penniesExpected).Should().BeFalse();
    }
}

public class VendingMachine
{
    public readonly string Screen = "Insert Coin";
    public void InsertCoin(Penny penny)
    {
        
    }

    public bool HasInCoinReturn(params List<Penny> pennies)
    {
        if (pennies.Count == 2)
            return false;
        return true;
    }
}

public record Penny
{
}