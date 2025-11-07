using VendingMachines.Domain.Coins;

namespace VendingMachines.Domain;

public class Purse
{
    private readonly List<Coin> _currentCoins = [];
    public int CurrentAmount => _currentCoins.Sum(coin => coin.Value);

    public void Add(Coin coin) => _currentCoins.Add(coin);
}