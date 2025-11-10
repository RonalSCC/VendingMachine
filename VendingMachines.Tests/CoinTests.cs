using AwesomeAssertions;
using VendingMachines.Domain;
using VendingMachines.Domain.Coins;

namespace VendingMachines.Tests;

public class CoinTests
{
    private readonly VendingMachine _vendingMachine = new(new TimerFake());

    [Fact]
    public void Cuando_LaMaquinaInicia_Debe_DecirInsertCoin()
    {
        _vendingMachine.Screen.Should().Be("INSERT COIN");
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

        _vendingMachine.Screen.Should().Be("0,05 US$");
        _vendingMachine.HasInCoinReturn([]).Should().BeTrue();
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeDosMonedasDeNickel_Debe_Mostrar10PesosEnLaPantalla()
    {
        _vendingMachine.InsertCoin(new Nickel());
        
        _vendingMachine.InsertCoin(new Nickel());

        _vendingMachine.Screen.Should().Be("0,10 US$");
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeTresMonedasDeNickel_Debe_Mostrar15PesosEnPantalla()
    {
        _vendingMachine.InsertCoin(new Nickel());
        _vendingMachine.InsertCoin(new Nickel());
        
        _vendingMachine.InsertCoin(new Nickel());

        _vendingMachine.Screen.Should().Be("0,15 US$");
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeUnaMonedaDeDime_Debe_Mostrar10PesosEnPantalla()
    {
        _vendingMachine.InsertCoin(new Dime());

        _vendingMachine.Screen.Should().Be("0,10 US$");
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeDosMonedasDeDime_Debe_Mostrar20PesosEnPantalla()
    {
        _vendingMachine.InsertCoin(new Dime());
        
        _vendingMachine.InsertCoin(new Dime());

        _vendingMachine.Screen.Should().Be("0,20 US$");
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeTresMonedasDeDime_Debe_Mostrar30PesosEnPantalla()
    {
        _vendingMachine.InsertCoin(new Dime());
        _vendingMachine.InsertCoin(new Dime());
        
        _vendingMachine.InsertCoin(new Dime());

        _vendingMachine.Screen.Should().Be("0,30 US$");
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeUnaMonedaDeQuarter_Debe_Mostrar25PesosEnPantalla()
    {
        _vendingMachine.InsertCoin(new Quarter());

        _vendingMachine.Screen.Should().Be("0,25 US$");
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeDosMonedasDeQuarter_Debe_Mostrar50PesosEnPantalla()
    {
        _vendingMachine.InsertCoin(new Quarter());
        
        _vendingMachine.InsertCoin(new Quarter());
        
        _vendingMachine.Screen.Should().Be("0,50 US$");
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeTresMonedasDeQuarter_Debe_Mostrar75EnPantalla()
    {
        _vendingMachine.InsertCoin(new Quarter());
        _vendingMachine.InsertCoin(new Quarter());
        
        _vendingMachine.InsertCoin(new Quarter());
        
        _vendingMachine.Screen.Should().Be("0,75 US$");
    }

    [Fact]
    public void Cuando_LaMaquinaRecibeUnaMonedaDeNickelUnaDeDimeUnaDeQuarter_Debe_MostrarEnPantalla40()
    {
        _vendingMachine.InsertCoin(new Nickel());
        _vendingMachine.InsertCoin(new Dime());
        
        _vendingMachine.InsertCoin(new Quarter());

        _vendingMachine.Screen.Should().Be("0,40 US$");
    }

    [Fact]
    public void
        Cuando_LaMaquinaRecibeVariasMonedasYSeleccionanElBotonDeDevolverMonedas_Debe_QuedarEnLaBandejaElDineroIngresado()
    {
        var vendingMachine = new VendingMachineTestBuilder()
            .WithQuarters(3)
            .WithDimes(3)
            .WithNickels(2)
            .Build();

        vendingMachine.ReturnCoins();

        vendingMachine.HasInCoinReturn([
            new Quarter(),
            new Quarter(),
            new Quarter(),
            new Dime(),
            new Dime(),
            new Dime(),
            new Nickel(),
            new Nickel()
        ]).Should().BeTrue();
    }
}