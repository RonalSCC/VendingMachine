using AwesomeAssertions;
using VendingMachines.Domain.Coins;
using VendingMachines.Domain.Products;

namespace VendingMachines.Tests;

public class MakeChangeTests
{
    [Fact]
    public void Cuando_SeleccionanColaYElSaldoEs_2_00_Debe_LaBandejaDeMonedasTener_1_00()
    {
        var (vendingMachine, timer) = new VendingMachineTestBuilder()
            .WithQuarters(4)
            .WithDimes(10)
            .BuildWithTimer();

        vendingMachine.SelectProduct(new Cola());
        
        vendingMachine.HasInCoinReturn([
            new Dime(),
            new Dime(),
            new Dime(),
            new Dime(),
            new Dime(),
            new Dime(),
            new Dime(),
            new Dime(),
            new Dime(),
            new Dime()
        ]).Should().BeTrue();
    }
    
    [Fact]
    public void
        Cuando_Ingresan1Quarter4DimesY2NickelsYSeleccionanElBotonDeDevolverMonedas_Debe_QuedarEnLaBandejaElDineroIngresado()
    {
        var vendingMachine = new VendingMachineTestBuilder()
            .WithQuarters(1)
            .WithDimes(4)
            .WithNickels(1)
            .Build();

        vendingMachine.ReturnCoins();

        vendingMachine.HasInCoinReturn([
            new Quarter(),
            new Dime(),
            new Dime(),
            new Dime(),
            new Dime(),
            new Nickel()
        ]).Should().BeTrue();
    }
}