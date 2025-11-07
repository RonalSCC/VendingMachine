namespace VendingMachines.Tests;

public class VendingMachine
{
    public string Screen = "Insert Coin";
    private readonly List<Moneda> _pennies = []; 
    public void InsertCoin(Moneda penny)
    {
        if (penny is Nickel)
        {
            Screen = "5$";
        }
        else
        {
            _pennies.Add(penny);
        }
    }

    public bool HasInCoinReturn(params List<Moneda> pennies)
        => _pennies.SequenceEqual(pennies);
}