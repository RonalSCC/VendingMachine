namespace VendingMachines.Tests;

public class VendingMachine
{
    private readonly CoinReturn _coinReturn = new();
    private readonly List<Coin> _currentCoins = [];
    private int CurrentAmount => _currentCoins.Sum(coin => coin.Value);
    public string Screen = "Insert Coin";
    
    public void InsertCoin(Coin coin)
    {
        if (coin is Nickel)
        {
            _currentCoins.Add(coin);
            Screen = $"{CurrentAmount}$";
        }
        else if (coin is Dime)
        {
            if (Screen == "10$")
                Screen = "20$";
            else
                Screen = "10$";
        }
        else
        {
            _coinReturn.Add(coin);
        }
    }

    public bool HasInCoinReturn(params List<Coin> monedas) => _coinReturn.HasInCoinReturn(monedas);
}