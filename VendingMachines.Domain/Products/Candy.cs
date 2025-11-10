namespace VendingMachines.Domain.Products;

public record Candy : Product
{
    public override double Value => 0.65;
}