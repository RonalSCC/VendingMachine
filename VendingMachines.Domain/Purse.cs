using VendingMachines.Domain.Coins;

namespace VendingMachines.Domain;

public class Purse
{
    private List<Coin> _currentCoins = [];
    public double CurrentAmount => _currentCoins.Sum(coin => coin.Value);

    public void Add(Coin coin) => _currentCoins.Add(coin);
    public bool IsThereEnoughMoney(double productValue) => CurrentAmount >= productValue;

    public void SubtractFromTheBalance(double productValue)
    {
        var profitCoins = new List<Coin>();
        foreach (var coin in _currentCoins.OrderByDescending(coin => coin.Value))
        {
            var amount = profitCoins.Sum(coin => coin.Value);

            if (productValue > amount)
            {
                profitCoins.Add(coin);
                _currentCoins.Remove(coin);
            }
            else
                break; 
        }
    }
}