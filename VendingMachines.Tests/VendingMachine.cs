namespace VendingMachines.Tests;

public class VendingMachine
{
    private readonly CoinReturn _coinReturn = new();
    // private readonly List<Coin> _currentCoins = [];
    // private int CurrentAmount => _currentCoins.Sum(coin => coin.Value);
    public string Screen = "Insert Coin";
    
    public void InsertCoin(Coin coin)
    {
        // if (coin is Nickel)
        // {
        //     _currentCoins.Add(coin);
        //     Screen = $"{CurrentAmount}$";
        // }
        if (coin is Nickel)
        {
            if (Screen == "5$")
                Screen = "10$";
            else if (Screen == "10$")
                Screen = "15$";
            else
                Screen = "5$";
        }
        else if(coin is Dime)
        {
            if (Screen == "10$")
                Screen = "20$";
            else if (Screen == "20$")
                Screen = "30$";
            else
                Screen = "10$";
        }
        else if(coin is Penny)
        {
            _coinReturn.Add(coin);
        }
        else
        {
            if (Screen == "25$")
                Screen = "50$";
            else if (Screen == "50$")
                Screen = "75$";
            else
                Screen = "25$";
        }

    }

    public bool HasInCoinReturn(params List<Coin> monedas) => _coinReturn.HasInCoinReturn(monedas);
}