namespace VendingMachines.Domain.Products;

public record Cola : Product
{
    public override decimal Value => new(1.00);
}