namespace VendingMachines.Domain.Products;

public record Chips : Product
{
    public override double Value => 0.50;
}