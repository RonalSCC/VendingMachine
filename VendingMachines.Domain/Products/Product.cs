namespace VendingMachines.Domain.Products;

public abstract record Product
{
    public abstract decimal Value { get; }
};