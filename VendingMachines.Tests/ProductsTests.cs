using AwesomeAssertions;
using VendingMachines.Domain.Coins;
using VendingMachines.Domain.Products;

namespace VendingMachines.Tests;

public class ProductsTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(2, 0)]
    [InlineData(4, 0)]
    [InlineData(6, 0)]
    [InlineData(8, 1)]
    [InlineData(9, 1)]
    public void Cuando_SeleccionenColaYNoHayaDineroSuficiente_Debe_MostrarEnPantallaPrice1US(int countOfDimes, int countOfNickels)
    {
        var vendingMachine = new VendingMachineTestBuilder()
            .WithDimes(countOfDimes)
            .WithNickels(countOfNickels)
            .Build();
        
        vendingMachine.SelectProduct(new Cola());

        vendingMachine.Screen.Should().Be("PRICE 1,00 US$");
    }
    
    [Fact]
    public void Cuando_SeleccionenColaYElSaldoSeaIgualAlPrecioDelProducto_Debe_MostrarThankYou()
    {
        var vendingMachine = new VendingMachineTestBuilder()
            .WithQuarters(4)
            .Build();
        
        vendingMachine.SelectProduct(new Cola());

        vendingMachine.Screen.Should().Be("THANK YOU");
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(2, 0)]
    [InlineData(3, 0)]
    [InlineData(4, 0)]
    [InlineData(4, 1)]
    public void Cuando_SeleccionenChipsYNoHaySuficienteSaldo_Debe_MostrarPRICE0_50US(int countOfDimes, int countOfNickels)
    {
        var vendingMachine = new VendingMachineTestBuilder()
            .WithDimes(countOfDimes)
            .WithNickels(countOfNickels)
            .Build();
        
        vendingMachine.SelectProduct(new Chips());

        vendingMachine.Screen.Should().Be("PRICE 0,50 US$");
    }

    [Fact]
    public void Cuando_SeleccionenChipsYElSaldoEsIgualAlPrecioDelProducto_Debe_MostrarTHANKYOU()
    {
        var vendingMachine = new VendingMachineTestBuilder()
            .WithQuarters(2)
            .Build();
        
        vendingMachine.SelectProduct(new Chips());

        vendingMachine.Screen.Should().Be("THANK YOU");
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(2, 0)]
    [InlineData(2, 1)]
    [InlineData(2, 2)]
    public void Cuando_SeleccionenCaramelosYElSaldoSeaInsuficiente_Debe_MostrarPRICE0_65US(int countOfQuarters, int countOfNickels)
    {
        var vendingMachine = new VendingMachineTestBuilder().Build();
        
        vendingMachine.SelectProduct(new Candy());

        vendingMachine.Screen.Should().Be("PRICE 0,65 US$");
    }

    [Fact]
    public void Cuando_SeleccionenCaramelosYElSaldoSeaIgualAlPrecioDelProducto_Debe_MostrarTHANK_YOU()
    {
        var vendingMachine = new VendingMachineTestBuilder()
            .WithQuarters(2)
            .WithDimes(1)
            .WithNickels(1)
            .Build();
        
        vendingMachine.SelectProduct(new Candy());

        vendingMachine.Screen.Should().Be("THANK YOU");
    }

    [Fact]
    public void Cuando_SeleccionenColaYElSaldoSea_1_00_Debe_MostrarTHANK_YOUyDespuesDe5SegundosINSERT_COIN()
    {
        var (vendingMachine, timerFake) = new VendingMachineTestBuilder()
            .WithQuarters(4)
            .BuildWithTimer();
        
        vendingMachine.SelectProduct(new Cola());

        vendingMachine.Screen.Should().Be("THANK YOU");
        timerFake.Advance(TimeSpan.FromSeconds(4));
        vendingMachine.Screen.Should().Be("THANK YOU");
        timerFake.Advance(TimeSpan.FromSeconds(1));
        vendingMachine.Screen.Should().Be("INSERT COIN");
    }
    
    [Fact]
    public void Cuando_SeleccionenChipsYElSaldoSea_0_50_Debe_MostrarTHANK_YOUyDespuesDe5SegundosINSERT_COIN()
    {
        var (vendingMachine, timerFake) = new VendingMachineTestBuilder()
            .WithDimes(5)
            .BuildWithTimer();
        
        vendingMachine.SelectProduct(new Chips());

        vendingMachine.Screen.Should().Be("THANK YOU");
        timerFake.Advance(TimeSpan.FromSeconds(4));
        vendingMachine.Screen.Should().Be("THANK YOU");
        timerFake.Advance(TimeSpan.FromSeconds(1));
        vendingMachine.Screen.Should().Be("INSERT COIN");
    }
    
    [Fact]
    public void Cuando_SeleccionenCaramelosYElSaldoSea_0_65_Debe_MostrarTHANK_YOUyDespuesDe5SegundosINSERT_COIN()
    {
        var (vendingMachine, timerFake) = new VendingMachineTestBuilder()
            .WithQuarters(2)
            .WithDimes(1)
            .WithNickels(1)
            .BuildWithTimer();
        
        vendingMachine.SelectProduct(new Candy());

        vendingMachine.Screen.Should().Be("THANK YOU");
        timerFake.Advance(TimeSpan.FromSeconds(4));
        vendingMachine.Screen.Should().Be("THANK YOU");
        timerFake.Advance(TimeSpan.FromSeconds(1));
        vendingMachine.Screen.Should().Be("INSERT COIN");
    }

    [Fact]
    public void Cuando_SeleccionenColaYElSaldoSea_1_50_Debe_MostrarEnPantallaTHANK_YOUyDespuesDe5Segundos_INSERT_COIN()
    {
        var (vendingMachine, timer) = new VendingMachineTestBuilder()
            .WithQuarters(6)
            .BuildWithTimer();
        
        vendingMachine.SelectProduct(new Cola());

        vendingMachine.Screen.Should().Be("THANK YOU");
        timer.Advance(TimeSpan.FromSeconds(5));
        vendingMachine.Screen.Should().Be("INSERT COIN");
    }

    [Fact]
    public void Cuando_SeleccionanChipsYElSaldoEs_1_50_DebeMostrarEnPantallaTHANK_YOU_Y5SegundosDespues_INSERT_COIN()
    {
        var (vendingMachine, timer) = new VendingMachineTestBuilder()
            .WithQuarters(6)
            .BuildWithTimer();
        
        vendingMachine.SelectProduct(new Chips());

        vendingMachine.Screen.Should().Be("THANK YOU");
        timer.Advance(TimeSpan.FromSeconds(5));
        vendingMachine.Screen.Should().Be("INSERT COIN");
    }

    [Fact]
    public void Cuando_SeleccionanCaramelosYElSaldoEs_1_00_DebeMostrarEnPantallaTHANK_YOU_Y5SegundosDespues_INSERT_COIN()
    {
        var (vendingMachine, timer) = new VendingMachineTestBuilder()
            .WithQuarters(2)
            .WithDimes(3)
            .WithNickels(4)
            .BuildWithTimer(); 
        
        vendingMachine.SelectProduct(new Candy());

        vendingMachine.Screen.Should().Be("THANK YOU");
        timer.Advance(TimeSpan.FromSeconds(5));
        vendingMachine.Screen.Should().Be("INSERT COIN");
    }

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
    public void Cuando_SeleccionanChipsLuegoCandyYElSaldoEs_2_00_Debe_MostrarEnPantallaPrice0_65US()
    {
        var (vendingMachine, timer) = new VendingMachineTestBuilder()
            .WithQuarters(4)
            .WithDimes(8)
            .WithNickels(4)
            .BuildWithTimer();
        vendingMachine.SelectProduct(new Chips());
        timer.Advance(TimeSpan.FromSeconds(5));
        
        vendingMachine.SelectProduct(new Candy());
        
        vendingMachine.Screen.Should().Be("PRICE 0,65 US$");
    }
}