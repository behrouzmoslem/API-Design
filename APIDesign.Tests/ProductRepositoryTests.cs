using ApiDemo.Repositories;
using Xunit;

namespace APIDesign.Tests.Repositories;

public class ProductRepositoryTests
{
    private readonly ProductRepository _repository = new();

    [Fact]
    public void GetAll_ReturnsSeededProducts()
    {
        var products = _repository.GetAll().ToList();

        Assert.NotEmpty(products);
        Assert.Equal(3, products.Count);
    }

    [Fact]
    public void GetById_ExistingId_ReturnsProduct()
    {
        var product = _repository.GetById(1);

        Assert.NotNull(product);
        Assert.Equal("Laptop", product!.Name);
    }

    [Fact]
    public void GetById_NonExistingId_ReturnsNull()
    {
        var product = _repository.GetById(999);

        Assert.Null(product);
    }

    [Fact]
    public void Add_ValidProduct_ReturnsWithIncrementedId()
    {
        var newProduct = new Product { Name = "Monitor", Price = 5000000, Description = "4K Monitor" };

        var result = _repository.Add(newProduct);

        Assert.Equal(4, result.Id);
        Assert.Equal("Monitor", result.Name);
        Assert.Contains(result, _repository.GetAll());
    }

    [Fact]
    public void Update_ExistingProduct_ReturnsTrue()
    {
        var updated = new Product { Name = "Laptop Pro", Price = 45000000, Description = "Updated" };

        var result = _repository.Update(1, updated);

        Assert.True(result);
        var product = _repository.GetById(1);
        Assert.Equal("Laptop Pro", product!.Name);
        Assert.Equal(45000000, product.Price);
    }

    [Fact]
    public void Update_NonExistingProduct_ReturnsFalse()
    {
        var updated = new Product { Name = "Ghost", Price = 0 };

        var result = _repository.Update(999, updated);

        Assert.False(result);
    }

    [Fact]
    public void Delete_ExistingProduct_ReturnsTrue()
    {
        var result = _repository.Delete(2);

        Assert.True(result);
        Assert.Null(_repository.GetById(2));
    }

    [Fact]
    public void Delete_NonExistingProduct_ReturnsFalse()
    {
        var result = _repository.Delete(999);

        Assert.False(result);
    }

    [Fact]
    public void Add_MultipleProducts_IncrementsIdsCorrectly()
    {
        var p1 = _repository.Add(new Product { Name = "A", Price = 1 });
        var p2 = _repository.Add(new Product { Name = "B", Price = 2 });

        Assert.Equal(p1.Id + 1, p2.Id);
    }
}
