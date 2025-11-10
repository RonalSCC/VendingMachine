using AwesomeAssertions;
using VendingMachines.Domain;
using VendingMachines.Domain.Coins;

namespace VendingMachines.Tests;

public class ProductsTests
{
    [Fact]
    public void Cuando_SeleccionenColaYNoHayaDineroSuficiente_Debe_MostrarEnPantallaPrice1US()
    {
        var vendingMachine = new VendingMachine();

        vendingMachine.SelectProduct(new Cola());

        vendingMachine.Screen.Should().Be("PRICE 1,00 US$");
    }

    [Fact]
    public void Cuando_SeleccionenColaYElSaldoSea0_95_Debe_MostrarPRICE_1_00US()
    {
        var vendingMachine = new VendingMachine();
        vendingMachine.InsertCoin(new Quarter());
        vendingMachine.InsertCoin(new Quarter());
        vendingMachine.InsertCoin(new Dime());
        vendingMachine.InsertCoin(new Dime());
        vendingMachine.InsertCoin(new Dime());
        vendingMachine.InsertCoin(new Dime());
        vendingMachine.InsertCoin(new Nickel());

        vendingMachine.SelectProduct(new Cola());

        vendingMachine.Screen.Should().Be("PRICE 1,00 US$");
    }
    
    [Fact]
    public void Cuando_SeleccionenColaYElSaldoSeaIgualAlPrecioDelProducto_Debe_MostrarThankYou()
    {
        var vendingMachine = new VendingMachine();
        vendingMachine.InsertCoin(new Quarter());
        vendingMachine.InsertCoin(new Quarter());
        vendingMachine.InsertCoin(new Quarter());
        vendingMachine.InsertCoin(new Quarter());
        
        vendingMachine.SelectProduct(new Cola());

        vendingMachine.Screen.Should().Be("THANK YOU");
    }

    [Fact]
    public void Cuando_SeleccionenChipsYNoHaySuficienteSaldo_Debe_MostrarPRICE0_50US()
    {
        var vendingMachine = new VendingMachine();
        
        vendingMachine.SelectProduct(new Chips());

        vendingMachine.Screen.Should().Be("PRICE 0,50 US$");
    }

    [Fact]
    public void Cuando_SeleccionenChipsYElSaldoSea0_45_Debe_MostrarPRICE_0_50US()
    {
        var vendingMachine = new VendingMachine();
        vendingMachine.InsertCoin(new Quarter());
        vendingMachine.InsertCoin(new Dime());
        vendingMachine.InsertCoin(new Dime());
        
        vendingMachine.SelectProduct(new Chips());

        vendingMachine.Screen.Should().Be("PRICE 0,50 US$");
    }

    [Fact]
    public void Cuando_SeleccionenChipsYElSaldoEsIgualAlPrecioDelProducto_Debe_MostrarTHANKYOU()
    {
        var vendingMachine = new VendingMachine();
        vendingMachine.InsertCoin(new Quarter());
        vendingMachine.InsertCoin(new Quarter());
        
        vendingMachine.SelectProduct(new Chips());

        vendingMachine.Screen.Should().Be("THANK YOU");
    }

    [Fact]
    public void Cuando_SeleccionenCaramelosYElSaldoSeaInsuficiente_Debe_MostrarPRICE0_65US()
    {
        var vendingMachine = new VendingMachine();
        
        vendingMachine.SelectProduct(new Candy());

        vendingMachine.Screen.Should().Be("PRICE 0,65 US$");
    }

    [Fact]
    public void Cuando_SeleccionenCaramelosYElSaldoSea_0_60_Debe_MostrarPRICE_0_65US()
    {
        var vendingMachine = new VendingMachine();
        vendingMachine.InsertCoin(new Quarter());
        vendingMachine.InsertCoin(new Quarter());
        vendingMachine.InsertCoin(new Dime());
        
        vendingMachine.SelectProduct(new Candy());

        vendingMachine.Screen.Should().Be("PRICE 0,65 US$");
    }

    [Fact]
    public void Cuando_SeleccionenCaramelosYElSaldoSeaIgualAlPrecioDelProducto_Debe_MostrarTHANK_YOU()
    {
        var vendingMachine = new VendingMachine();
        vendingMachine.InsertCoin(new Quarter());
        vendingMachine.InsertCoin(new Quarter());
        vendingMachine.InsertCoin(new Dime());
        vendingMachine.InsertCoin(new Nickel());
        
        vendingMachine.SelectProduct(new Candy());

        vendingMachine.Screen.Should().Be("THANK YOU");
    }
}