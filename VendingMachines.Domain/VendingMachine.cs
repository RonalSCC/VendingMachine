using VendingMachines.Domain.Coins;
using VendingMachines.Domain.Products;
using VendingMachines.Domain.Timer;

namespace VendingMachines.Domain;

public class VendingMachine(ITimerVendingMachine timer)
{
    private readonly CoinReturn _coinReturn = new();
    private readonly Purse _purse = new();
    public string Screen { get; private set; } = "INSERT COIN";

    public void InsertCoin(Coin coin)
    {
        if (coin is Penny)
        {
            _coinReturn.Add(coin);
            return;
        }

        _purse.Add(coin);
        Screen = FormatValueWithTwoDecimals(_purse.CurrentAmount);
    }

    public bool HasInCoinReturn(params List<Coin> monedas) => _coinReturn.HasInCoinReturn(monedas);

    public void SelectProduct(Product product)
    {
        if (_purse.IsThereEnoughMoney(product.Value))
        {
            _purse.SubtractFromTheBalance(product.Value);
            _coinReturn.AddRange(_purse.GetCurrentCoins());
            timer.Schedule(TimeSpan.FromSeconds(5), () => _purse.Clear());
            Screen = "THANK YOU";
        }
        else
        {
            Screen = $"PRICE {FormatValueWithTwoDecimals(product.Value)}";
        }

        NormalizeScreenAfterFiveSeconds();
    }

    private void NormalizeScreenAfterFiveSeconds()
    {
        timer.Schedule(TimeSpan.FromSeconds(5), () =>
        {
            Screen = _purse.CurrentAmount > 0 
                ? FormatValueWithTwoDecimals(_purse.CurrentAmount) 
                : "INSERT COIN";
        });
    }

    private static string FormatValueWithTwoDecimals(decimal value) => value.ToString("N2") + " US$";

    public void ReturnCoins()
    {
        _coinReturn.AddRange([
            new Quarter(),
            new Quarter(),
            new Quarter(),
            new Dime(),
            new Dime(),
            new Dime(),
            new Nickel(),
            new Nickel()
        ]);
    }
}