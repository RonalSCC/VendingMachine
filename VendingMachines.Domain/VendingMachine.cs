using VendingMachines.Domain.Coins;
using VendingMachines.Domain.Products;

namespace VendingMachines.Domain;

public class VendingMachine(ITimerVm timer)
{
    private readonly CoinReturn _coinReturn = new();
    private readonly Purse _purse = new();
    public string Screen { get; private set; } = "Insert Coin";

    public void InsertCoin(Coin coin)
    {
        if (coin is Penny)
        {
            _coinReturn.Add(coin);
            return;
        }

        _purse.Add(coin);
        Screen = FormatValueWithTwoDecimals(_purse.CurrentAmount) + "$";
    }

    public bool HasInCoinReturn(params List<Coin> monedas) => _coinReturn.HasInCoinReturn(monedas);

    public void SelectProduct(Product product)
    {
        if (_purse.IsThereEnoughMoney(product.Value))
        {
            _purse.SubtractFromTheBalance(product.Value);
            Screen = "THANK YOU";
        }
        else
        {
            Screen = $"PRICE {FormatValueWithTwoDecimals(product.Value)} US$";
        }
        
        timer.Schedule(TimeSpan.FromSeconds(5), () =>
        {
            if (_purse.CurrentAmount == 0.5)
                Screen = "0,50$";
            else if (_purse.CurrentAmount == 1)
                Screen = "1,00$";
            else
                Screen = "INSERT COIN";
        });
    }

    private static string FormatValueWithTwoDecimals(double value) => value.ToString("N2");
}