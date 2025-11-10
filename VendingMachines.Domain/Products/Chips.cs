namespace VendingMachines.Domain.Products;

public record Chips : Product
{
    public override decimal Value => new(0.50);
}