public class Product
{
    private string _name;
    private int _productId;
    private decimal _pricePerUnit;
    private int _quantity;

    public Product(
        string name,
        int productId,
        decimal pricePerUnit,
        int quantity)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Product name cannot be empty.", nameof(name));
        }

        if (pricePerUnit < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pricePerUnit), "Product price cannot be negative.");
        }

        if (quantity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Product quantity cannot be negative.");
        }

        _name = name;
        _productId = productId;
        _pricePerUnit = pricePerUnit;
        _quantity = quantity;
    }

    public string GetName()
    {
        return _name;
    }

    public int GetProductId()
    {
        return _productId;
    }

    public decimal GetPricePerUnit()
    {
        return _pricePerUnit;
    }

    public int GetQuantity()
    {
        return _quantity;
    }

    public decimal GetTotalCost()
    {
        return _pricePerUnit * _quantity;
    }
}
