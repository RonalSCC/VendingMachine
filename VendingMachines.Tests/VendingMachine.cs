namespace VendingMachines.Tests;

public class VendingMachine
{
    public string Screen = "Insert Coin";
    private readonly CoinReturn _coinReturn = new(); 
    public void InsertCoin(Moneda moneda)
    {
        if (moneda is Nickel)
        {
            if (Screen == "5$")
                Screen = "10$";
            else
                Screen = "5$";
        }
        else
        {
            _coinReturn.Add(moneda);
        }
    }

    public bool HasInCoinReturn(params List<Moneda> monedas) => _coinReturn.HasInCoinReturn(monedas);
}

public class CoinReturn
{
    private readonly List<Moneda> _coins = [];

    public void Add(Moneda moneda) => _coins.Add(moneda);
    public bool HasInCoinReturn(params List<Moneda> monedas)
        => _coins.SequenceEqual(monedas);
}