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
        Screen = _purse.CurrentAmount + "$";
    }

    public bool HasInCoinReturn(params List<Coin> monedas) => _coinReturn.HasInCoinReturn(monedas);

    public void SelectProduct(Product product)
    {
        if (product is Chips)
        {
            if (_purse.CurrentAmount < 50)
                Screen = "PRICE 0,50 US$";
            else
                Screen = "THANK YOU";
            
            // timer.Schedule(TimeSpan.FromSeconds(5), () => { Screen = "INSERT COIN";});
        }
        else if (product is Candy)
        {
            if (_purse.CurrentAmount < 65)
                Screen = "PRICE 0,65 US$";
            else
                Screen = "THANK YOU";
        }
        else
        {
            if(_purse.CurrentAmount < 100)
                Screen = "PRICE 1,00 US$";
            else
                Screen = "THANK YOU";
            
        }
        timer.Schedule(TimeSpan.FromSeconds(5), () => { Screen = "INSERT COIN";});
        
    }
}