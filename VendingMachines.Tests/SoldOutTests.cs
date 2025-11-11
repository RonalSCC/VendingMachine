using AwesomeAssertions;
using VendingMachines.Domain;
using VendingMachines.Domain.Products;

namespace VendingMachines.Tests;

public class SoldOutTests
{
    [Fact]
    public void Cuando_SeleccionanUnProductoYNoHayStock_Debe_MostrarEnPantallaSOLD_OUT()
    {
        var vendingMachine = new VendingMachineTestBuilder()
            .WithStock(new Stock(0,0,0))
            .Build();
        
        vendingMachine.SelectProduct(new Cola());

        vendingMachine.Screen.Should().Be("SOLD OUT");
    }

    [Fact]
    public void Cuando_SeleccionanUnProductoYNoHayStock_Debe_MostrarEnPantallaSOLD_OUTyDespuesDe5SegundosINSERT_COIN()
    {
        var (vendingMachine, programmer) = new VendingMachineTestBuilder()
            .WithStock(new Stock(0, 0, 0))
            .BuildWithTimer();
        
        vendingMachine.SelectProduct(new Cola());

        vendingMachine.Screen.Should().Be("SOLD OUT");
        programmer.Advance(TimeSpan.FromSeconds(5));
        vendingMachine.Screen.Should().Be("INSERT COIN");
    }

    [Fact]
    public void
        Cuando_SeleccionanUnProductoYNoHayStockPeroTiene_0_50_DeSaldo_Debe_MostrarEnPantallaSOLD_OUTyDespuesDe5Segundos_0_50()
    {
        var (vendingMachine, programmer) = new VendingMachineTestBuilder()
            .WithStock(new Stock(0, 0, 0))
            .WithQuarters(2)
            .BuildWithTimer();
        
        vendingMachine.SelectProduct(new Chips());

        vendingMachine.Screen.Should().Be("SOLD OUT");
        programmer.Advance(TimeSpan.FromSeconds(5));
        vendingMachine.Screen.Should().Be("0,50 US$");
    }
}