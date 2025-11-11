using VendingMachines.Domain.Products;

namespace VendingMachines.Domain;

public class Stock(int countOfColas, int countOfChips, int countOfCandies)
{
    public bool IsAvailable(Product product)
    {
        switch (product)
        {
            case Cola:
                return countOfColas > 1;
            case Chips:
                return countOfChips > 1;
            default:
                return countOfCandies > 1;
        }
    }
}