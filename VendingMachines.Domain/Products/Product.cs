namespace VendingMachines.Domain.Products;

public abstract record Product
{
    public abstract double Value { get; }
};