using AwesomeAssertions;
using VendingMachines.Domain.Coins;

namespace VendingMachines.Tests;

public class ReturnCoinsTests
{
    [Fact]
    public void
        Cuando_Ingresan3Quarter3DimesY2NickelsYSeleccionanElBotonDeDevolverMonedas_Debe_QuedarEnLaBandejaElDineroIngresado()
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

    [Fact]
    public void Cuando_Ingresan2QuartersY2DimesYRetornanLasMonedas_Debe_MostrarEnPantallaINSERT_COIN()
    {
        var vendingMachine = new VendingMachineTestBuilder()
            .WithQuarters(2)
            .WithDimes(1)
            .Build(); 
        
        vendingMachine.ReturnCoins();

        vendingMachine.Screen.Should().Be("INSERT COIN");
    }
}