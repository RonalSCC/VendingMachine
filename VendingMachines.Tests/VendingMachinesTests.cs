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

        var penny = new Penny();
        vendingMachine.InsertCoin(penny);

        vendingMachine.HasInCoinReturn(penny).Should().BeTrue();
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeTresMonedasDePenny_NoDebe_HaberDosMonedasEnLaBandejaDeRetorno()
    {
        var vendingMachine = new VendingMachine();
        var pennyOne = new Penny();
        var pennyTwo = new Penny();
        
        vendingMachine.InsertCoin(pennyOne);
        vendingMachine.InsertCoin(pennyTwo);
        vendingMachine.InsertCoin(new Penny());

        List<Penny> penniesExpected = [pennyOne, pennyTwo];

        vendingMachine.HasInCoinReturn(penniesExpected).Should().BeFalse();
    }

    [Fact]
    public void
        Cuando_LaMaquinaRecibeCincoMonedasDePenny_NoDebe_HaberUnaCantidadDiferenteDeMonedasEnLaBandejaDeRetorno()
    {
        var vendingMachine = new VendingMachine();
        var pennyOne = new Penny();
        var pennyTwo = new Penny();
        var pennyThree = new Penny();
        var pennyFour = new Penny();
        var pennyFive = new Penny();
        
        vendingMachine.InsertCoin(pennyOne);
        vendingMachine.InsertCoin(pennyTwo);
        vendingMachine.InsertCoin(pennyThree);
        vendingMachine.InsertCoin(pennyFour);
        vendingMachine.InsertCoin(pennyFive);

        var twoPenniesExpected = new List<Penny> { pennyOne, pennyTwo };
        var threePenniesExpected = new List<Penny> { pennyOne, pennyTwo, pennyThree };
        var fourPenniesExpected = new List<Penny> { pennyOne, pennyTwo, pennyThree, pennyFour };
        var sixPenniesExpected = new List<Penny> { pennyOne, pennyTwo, pennyThree, pennyFour, pennyFive, new() };

        vendingMachine.HasInCoinReturn(twoPenniesExpected).Should().BeFalse();
        vendingMachine.HasInCoinReturn(threePenniesExpected).Should().BeFalse();
        vendingMachine.HasInCoinReturn(fourPenniesExpected).Should().BeFalse();
        vendingMachine.HasInCoinReturn(sixPenniesExpected).Should().BeFalse();
    }
}

public class VendingMachine
{
    public readonly string Screen = "Insert Coin";
    private readonly List<Penny> _pennies = []; 
    public void InsertCoin(Penny penny)
    {
        _pennies.Add(penny);
    }

    public bool HasInCoinReturn(params List<Penny> pennies)
        => _pennies.SequenceEqual(pennies);
}

public record Penny
{
}