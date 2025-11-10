using VendingMachines.Domain.Coins;

namespace VendingMachines.Domain;

public class Purse
{
    private readonly List<Coin> _currentCoins = [];
    public double CurrentAmount => _currentCoins.Sum(coin => coin.Value);

    public void Add(Coin coin) => _currentCoins.Add(coin);
    public bool IsThereEnoughMoney(double productValue) => CurrentAmount >= productValue;

    public void SubtractFromTheBalance(double productValue)
    {
        
    }
}