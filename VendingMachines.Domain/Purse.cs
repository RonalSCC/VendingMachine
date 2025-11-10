using VendingMachines.Domain.Coins;

namespace VendingMachines.Domain;

public class Purse
{
    private readonly List<Coin> _currentCoins = [];
    public decimal CurrentAmount => _currentCoins.Sum(coin => coin.Value);

    public void Add(Coin coin) => _currentCoins.Add(coin);
    public bool IsThereEnoughMoney(decimal productValue) => CurrentAmount >= productValue;
    public void SubtractFromTheBalance(decimal productValue)
    {
        var profitCoins = new List<Coin>();
        foreach (var coin in _currentCoins.OrderByDescending(coin => coin.Value).ToList())
        {
            var amount = profitCoins.Sum(profitCoin => profitCoin.Value) + coin.Value;
            if (productValue >= amount)
            {
                profitCoins.Add(coin);
                _currentCoins.Remove(coin);
            }
        }
    }

    public IReadOnlyList<Coin> GetCurrentCoins() => _currentCoins.AsReadOnly();
    public void Clear() => _currentCoins.Clear();
}