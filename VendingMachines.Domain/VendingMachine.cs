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
        Screen = _purse.CurrentAmount.ToString("N2") + "$";
    }

    public bool HasInCoinReturn(params List<Coin> monedas) => _coinReturn.HasInCoinReturn(monedas);

    public void SelectProduct(Product product)
    {
        if(_purse.CurrentAmount < product.Value)
            Screen = $"PRICE {product.Value.ToString("N2")} US$";
        else 
            Screen = "THANK YOU";
            
        timer.Schedule(TimeSpan.FromSeconds(5), () => { Screen = "INSERT COIN";});
        
    }
}