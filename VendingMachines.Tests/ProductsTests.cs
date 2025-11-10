using AwesomeAssertions;
using VendingMachines.Domain;
using VendingMachines.Domain.Coins;
using VendingMachines.Domain.Products;

namespace VendingMachines.Tests;

public class ProductsTests
{
    private readonly VendingMachine _vendingMachine = new(new TimerFake());

    [Fact]
    public void Cuando_SeleccionenColaYNoHayaDineroSuficiente_Debe_MostrarEnPantallaPrice1US()
    {
        _vendingMachine.SelectProduct(new Cola());

        _vendingMachine.Screen.Should().Be("PRICE 1,00 US$");
    }

    [Fact]
    public void Cuando_SeleccionenColaYElSaldoSea0_95_Debe_MostrarPRICE_1_00US()
    {
        _vendingMachine.InsertCoin(new Quarter());
        _vendingMachine.InsertCoin(new Quarter());
        _vendingMachine.InsertCoin(new Dime());
        _vendingMachine.InsertCoin(new Dime());
        _vendingMachine.InsertCoin(new Dime());
        _vendingMachine.InsertCoin(new Dime());
        _vendingMachine.InsertCoin(new Nickel());

        _vendingMachine.SelectProduct(new Cola());

        _vendingMachine.Screen.Should().Be("PRICE 1,00 US$");
    }
    
    [Fact]
    public void Cuando_SeleccionenColaYElSaldoSeaIgualAlPrecioDelProducto_Debe_MostrarThankYou()
    {
        _vendingMachine.InsertCoin(new Quarter());
        _vendingMachine.InsertCoin(new Quarter());
        _vendingMachine.InsertCoin(new Quarter());
        _vendingMachine.InsertCoin(new Quarter());
        
        _vendingMachine.SelectProduct(new Cola());

        _vendingMachine.Screen.Should().Be("THANK YOU");
    }

    [Fact]
    public void Cuando_SeleccionenChipsYNoHaySuficienteSaldo_Debe_MostrarPRICE0_50US()
    {
        _vendingMachine.SelectProduct(new Chips());

        _vendingMachine.Screen.Should().Be("PRICE 0,50 US$");
    }

    [Fact]
    public void Cuando_SeleccionenChipsYElSaldoSea0_45_Debe_MostrarPRICE_0_50US()
    {
        _vendingMachine.InsertCoin(new Quarter());
        _vendingMachine.InsertCoin(new Dime());
        _vendingMachine.InsertCoin(new Dime());
        
        _vendingMachine.SelectProduct(new Chips());

        _vendingMachine.Screen.Should().Be("PRICE 0,50 US$");
    }

    [Fact]
    public void Cuando_SeleccionenChipsYElSaldoEsIgualAlPrecioDelProducto_Debe_MostrarTHANKYOU()
    {
        _vendingMachine.InsertCoin(new Quarter());
        _vendingMachine.InsertCoin(new Quarter());
        
        _vendingMachine.SelectProduct(new Chips());

        _vendingMachine.Screen.Should().Be("THANK YOU");
    }

    [Fact]
    public void Cuando_SeleccionenCaramelosYElSaldoSeaInsuficiente_Debe_MostrarPRICE0_65US()
    {
        _vendingMachine.SelectProduct(new Candy());

        _vendingMachine.Screen.Should().Be("PRICE 0,65 US$");
    }

    [Fact]
    public void Cuando_SeleccionenCaramelosYElSaldoSea_0_60_Debe_MostrarPRICE_0_65US()
    {
        _vendingMachine.InsertCoin(new Quarter());
        _vendingMachine.InsertCoin(new Quarter());
        _vendingMachine.InsertCoin(new Dime());
        
        _vendingMachine.SelectProduct(new Candy());

        _vendingMachine.Screen.Should().Be("PRICE 0,65 US$");
    }

    [Fact]
    public void Cuando_SeleccionenCaramelosYElSaldoSeaIgualAlPrecioDelProducto_Debe_MostrarTHANK_YOU()
    {
        _vendingMachine.InsertCoin(new Quarter());
        _vendingMachine.InsertCoin(new Quarter());
        _vendingMachine.InsertCoin(new Dime());
        _vendingMachine.InsertCoin(new Nickel());
        
        _vendingMachine.SelectProduct(new Candy());

        _vendingMachine.Screen.Should().Be("THANK YOU");
    }

    [Fact]
    public void Cuando_SeleccionenColaYElSaldoSea_1_00_Debe_MostrarTHANK_YOUyDespuesDe5SegundosINSERT_COIN()
    {
        var timerFake = new TimerFake();
        var vendingMachine = new VendingMachine(timerFake);
        vendingMachine.InsertCoin(new Quarter());
        vendingMachine.InsertCoin(new Quarter());
        vendingMachine.InsertCoin(new Quarter());
        vendingMachine.InsertCoin(new Quarter());
        
        vendingMachine.SelectProduct(new Cola());

        vendingMachine.Screen.Should().Be("THANK YOU");
        timerFake.Advance(TimeSpan.FromSeconds(4));
        vendingMachine.Screen.Should().Be("THANK YOU");
        timerFake.Advance(TimeSpan.FromSeconds(1));
        vendingMachine.Screen.Should().Be("INSERT COIN");

    }
}