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

        List<Penny> penniesExpected = [new(), new()];

        vendingMachine.HasInCoinReturn(penniesExpected).Should().BeFalse();
    }

    [Fact]
    public void
        Cuando_LaMaquinaRecibeCincoMonedasDePenny_NoDebe_HaberUnaCantidadDiferenteDeMonedasEnLaBandejaDeRetorno()
    {
        var vendingMachine = new VendingMachine();
        
        vendingMachine.InsertCoin(new Penny());
        vendingMachine.InsertCoin(new Penny());
        vendingMachine.InsertCoin(new Penny());
        vendingMachine.InsertCoin(new Penny());
        vendingMachine.InsertCoin(new Penny());

        var twoPenniesExpected = new List<Penny> { new(), new() };
        var threePenniesExpected = new List<Penny> { new(), new(), new() };
        var fourPenniesExpected = new List<Penny> { new(), new(), new(), new() };
        var sixPenniesExpected = new List<Penny> { new(), new(), new(), new(), new(), new() };

        vendingMachine.HasInCoinReturn(twoPenniesExpected).Should().BeFalse();
        vendingMachine.HasInCoinReturn(threePenniesExpected).Should().BeFalse();
        vendingMachine.HasInCoinReturn(fourPenniesExpected).Should().BeFalse();
        vendingMachine.HasInCoinReturn(sixPenniesExpected).Should().BeFalse();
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