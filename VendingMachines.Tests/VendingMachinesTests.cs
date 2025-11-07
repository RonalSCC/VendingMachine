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

        List<Coin> penniesExpected = [pennyOne, pennyTwo];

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

        _vendingMachine.HasInCoinReturn([pennyOne, pennyTwo]).Should().BeFalse();
        _vendingMachine.HasInCoinReturn([pennyOne, pennyTwo, pennyThree]).Should().BeFalse();
        _vendingMachine.HasInCoinReturn([pennyOne, pennyTwo, pennyThree, pennyFour ]).Should().BeFalse();
        _vendingMachine.HasInCoinReturn([pennyOne, pennyTwo, pennyThree, pennyFour, pennyFive, new Penny()]).Should().BeFalse();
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

    [Fact]
    public void Cuando_LaMaquinaRecibeTresMonedasDeNickel_Debe_Mostrar15PesosEnPantalla()
    {
        _vendingMachine.InsertCoin(new Nickel());
        _vendingMachine.InsertCoin(new Nickel());
        
        _vendingMachine.InsertCoin(new Nickel());

        _vendingMachine.Screen.Should().Be("15$");
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeUnaMonedaDeDime_Debe_Mostrar10PesosEnPantalla()
    {
        _vendingMachine.InsertCoin(new Dime());

        _vendingMachine.Screen.Should().Be("10$");
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeDosMonedasDeDime_Debe_Mostrar20PesosEnPantalla()
    {
        _vendingMachine.InsertCoin(new Dime());
        
        _vendingMachine.InsertCoin(new Dime());

        _vendingMachine.Screen.Should().Be("20$");
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeTresMonedasDeDime_Debe_Mostrar30PesosEnPantalla()
    {
        _vendingMachine.InsertCoin(new Dime());
        _vendingMachine.InsertCoin(new Dime());
        
        _vendingMachine.InsertCoin(new Dime());

        _vendingMachine.Screen.Should().Be("30$");
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeUnaMonedaDeQuarter_Debe_Mostrar25PesosEnPantalla()
    {
        _vendingMachine.InsertCoin(new Quarter());

        _vendingMachine.Screen.Should().Be("25$");
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeDosMonedasDeQuarter_Debe_Mostrar50PesosEnPantalla()
    {
        _vendingMachine.InsertCoin(new Quarter());
        
        _vendingMachine.InsertCoin(new Quarter());
        
        _vendingMachine.Screen.Should().Be("50$");
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeTresMonedasDeQuarter_Debe_Mostrar75EnPantalla()
    {
        _vendingMachine.InsertCoin(new Quarter());
        _vendingMachine.InsertCoin(new Quarter());
        
        _vendingMachine.InsertCoin(new Quarter());
        
        _vendingMachine.Screen.Should().Be("75$");
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeUnaMonedaDeNickelUnaDeDimeUnaDeQuarter_Debe_MostrarEnPantalla40()
    {
        _vendingMachine.InsertCoin(new Nickel());
        _vendingMachine.InsertCoin(new Dime());
        
        _vendingMachine.InsertCoin(new Quarter());

        _vendingMachine.Screen.Should().Be("40$");
    }
}

public record Quarter : Coin
{
    public override int Value => 25;
}