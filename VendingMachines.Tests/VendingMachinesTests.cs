using AwesomeAssertions;

namespace VendingMachines.Tests;

public class VendingMachinesTests
{
    private VendingMachine _vendingMachine = new VendingMachine();

    [Fact]
    public void Cuando_LaMaquinaInicia_Debe_DecirInsertCoin()
    {
        _vendingMachine.Screen.Should().Be("Insert Coin");
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeMonedaDePenny_Debe_EstarEnLaBandejaDeRetorno()
    {
        var penny = new Penny();
        _vendingMachine.InsertCoin(penny);

        _vendingMachine.HasInCoinReturn(penny).Should().BeTrue();
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeTresMonedasDePenny_NoDebe_HaberDosMonedasEnLaBandejaDeRetorno()
    {
        var pennyOne = new Penny();
        var pennyTwo = new Penny();
        
        _vendingMachine.InsertCoin(pennyOne);
        _vendingMachine.InsertCoin(pennyTwo);
        _vendingMachine.InsertCoin(new Penny());

        List<Moneda> penniesExpected = [pennyOne, pennyTwo];

        _vendingMachine.HasInCoinReturn(penniesExpected).Should().BeFalse();
    }

    [Fact]
    public void
        Cuando_LaMaquinaRecibeCincoMonedasDePenny_NoDebe_HaberUnaCantidadDiferenteDeMonedasEnLaBandejaDeRetorno()
    {
        var pennyOne = new Penny();
        var pennyTwo = new Penny();
        var pennyThree = new Penny();
        var pennyFour = new Penny();
        var pennyFive = new Penny();
        
        _vendingMachine.InsertCoin(pennyOne);
        _vendingMachine.InsertCoin(pennyTwo);
        _vendingMachine.InsertCoin(pennyThree);
        _vendingMachine.InsertCoin(pennyFour);
        _vendingMachine.InsertCoin(pennyFive);

        var twoPenniesExpected = new List<Moneda> { pennyOne, pennyTwo };
        var threePenniesExpected = new List<Moneda> { pennyOne, pennyTwo, pennyThree };
        var fourPenniesExpected = new List<Moneda> { pennyOne, pennyTwo, pennyThree, pennyFour };
        var sixPenniesExpected = new List<Moneda> { pennyOne, pennyTwo, pennyThree, pennyFour, pennyFive, new Penny() };
        _vendingMachine.HasInCoinReturn(twoPenniesExpected).Should().BeFalse();
        _vendingMachine.HasInCoinReturn(threePenniesExpected).Should().BeFalse();
        _vendingMachine.HasInCoinReturn(fourPenniesExpected).Should().BeFalse();
        _vendingMachine.HasInCoinReturn(sixPenniesExpected).Should().BeFalse();
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeUnMonedaDeNickel_Debe_Mostrar5PesosEnPantallaYNoDebeEstarEnLaBandejaDeRetorno()
    {
        _vendingMachine.InsertCoin(new Nickel());

        _vendingMachine.Screen.Should().Be("5$");
        _vendingMachine.HasInCoinReturn([]).Should().BeTrue();
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeDosMonedasDeNickel_Debe_Mostrar10PesosEnLaPantalla()
    {
        _vendingMachine.InsertCoin(new Nickel());
        _vendingMachine.InsertCoin(new Nickel());

        _vendingMachine.Screen.Should().Be("10$");
    }
}