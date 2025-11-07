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

        List<Moneda> penniesExpected = [pennyOne, pennyTwo];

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

        var twoPenniesExpected = new List<Moneda> { pennyOne, pennyTwo };
        var threePenniesExpected = new List<Moneda> { pennyOne, pennyTwo, pennyThree };
        var fourPenniesExpected = new List<Moneda> { pennyOne, pennyTwo, pennyThree, pennyFour };
        var sixPenniesExpected = new List<Moneda> { pennyOne, pennyTwo, pennyThree, pennyFour, pennyFive, new Penny() };

        vendingMachine.HasInCoinReturn(twoPenniesExpected).Should().BeFalse();
        vendingMachine.HasInCoinReturn(threePenniesExpected).Should().BeFalse();
        vendingMachine.HasInCoinReturn(fourPenniesExpected).Should().BeFalse();
        vendingMachine.HasInCoinReturn(sixPenniesExpected).Should().BeFalse();
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeUnMonedaDeNickel_Debe_Mostrar5PesosEnPantallaYNoDebeEstarEnLaBandejaDeRetorno()
    {
        var vendingMachine = new VendingMachine();
        
        vendingMachine.InsertCoin(new Nickel());

        vendingMachine.Screen.Should().Be("5$");
        vendingMachine.HasInCoinReturn([]);
    }
    
}

public abstract record Moneda;
public record Nickel : Moneda
{
}

public class VendingMachine
{
    public string Screen = "Insert Coin";
    private readonly List<Moneda> _pennies = []; 
    public void InsertCoin(Moneda penny)
    {
        if (penny is Nickel)
        {
            Screen = "5$";
        }
        else
        {
            _pennies.Add(penny);
        }
    }

    public bool HasInCoinReturn(params List<Moneda> pennies)
        => _pennies.SequenceEqual(pennies);
}

public record Penny : Moneda
{
}