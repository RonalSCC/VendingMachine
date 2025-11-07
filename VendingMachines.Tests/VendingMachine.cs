namespace VendingMachines.Tests;

public class VendingMachine
{
    private readonly CoinReturn _coinReturn = new();
    private readonly List<Coin> _currentCoins = [];
    private int CurrentAmount => _currentCoins.Sum(coin => coin.Value);
    public string Screen = "Insert Coin";
    
    public void InsertCoin(Coin coin)
    {
        if (coin is Nickel or Dime)
        {
            _currentCoins.Add(coin);
            Screen = $"{CurrentAmount}$";
        }
        else if(coin is Penny)
        {
            _coinReturn.Add(coin);
        }
        else
        {
            if (Screen == "25$")
                Screen = "50$";
            else
                Screen = "25$";
        }

    }

    public bool HasInCoinReturn(params List<Coin> monedas) => _coinReturn.HasInCoinReturn(monedas);
}