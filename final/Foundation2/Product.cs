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
