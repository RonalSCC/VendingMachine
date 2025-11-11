using VendingMachines.Domain.Coins;
using VendingMachines.Domain.Products;
using VendingMachines.Domain.Programmer;

namespace VendingMachines.Domain;

public class VendingMachine(Stock stock, IChangeProgrammer timer)
{
    private readonly CoinReturn _coinReturn = new();
    private readonly Purse _purse = new();
    public string Screen { get; private set; } = "INSERT COIN";

    public void InsertCoin(Coin coin)
    {
        if (coin is Penny)
        {
            _coinReturn.Add(coin);
            return;
        }

        _purse.Add(coin);
        Screen = FormatValueWithTwoDecimals(_purse.CurrentAmount);
    }
    
    public void SelectProduct(Product product)
    {
        if (!stock.IsInStock(product))
        {
            Screen = "SOLD OUT";
            timer.Schedule(TimeSpan.FromSeconds(5), () => Screen = "INSERT COIN");
        }
        else
        {
            if (_purse.IsThereEnoughMoney(product.Value))
            {
                _purse.SubtractFromTheBalance(product.Value);
                AddCoinsOfThePurseInTheCoinReturn();
                timer.Schedule(TimeSpan.FromSeconds(5), () => _purse.Clear());
                Screen = "THANK YOU";
            }
            else
            {
                Screen = $"PRICE {FormatValueWithTwoDecimals(product.Value)}";
            }
            
            NormalizeScreenAfterFiveSeconds();
        }
        
    }

    private void NormalizeScreenAfterFiveSeconds()
    {
        timer.Schedule(TimeSpan.FromSeconds(5), SetScreenWithValueIfHaveAmountOrInsertCoin);
    }
    
    public void ReturnCoins()
    {
        AddCoinsOfThePurseInTheCoinReturn();
        _purse.Clear();
        SetScreenWithValueIfHaveAmountOrInsertCoin();
    }
    
    private void AddCoinsOfThePurseInTheCoinReturn()
    {
        _coinReturn.AddRange(_purse.GetCurrentCoins());
    }
    
    private void SetScreenWithValueIfHaveAmountOrInsertCoin()
    {
        Screen = _purse.CurrentAmount > 0 
            ? FormatValueWithTwoDecimals(_purse.CurrentAmount) 
            : "INSERT COIN";
    }
    
    private static string FormatValueWithTwoDecimals(decimal value) => value.ToString("N2") + " US$";
    
    public bool HasInCoinReturn(params List<Coin> monedas) => _coinReturn.HasInCoinReturn(monedas);
}