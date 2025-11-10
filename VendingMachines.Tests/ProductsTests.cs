using AwesomeAssertions;
using VendingMachines.Domain;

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
}