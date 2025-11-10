namespace VendingMachines.Domain.Products;

public record Candy : Product
{
    public override decimal Value => new(0.65);
}