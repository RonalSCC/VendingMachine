namespace VendingMachines.Tests;

public class CoinReturn
{
    private readonly List<Coin> _coins = [];

    public void Add(Coin coin) => _coins.Add(coin);
    public bool HasInCoinReturn(params List<Coin> monedas)
        => _coins.SequenceEqual(monedas);
}