using ApiDemo.Controllers;
using ApiDemo.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace APIDesign.Tests.Controllers;

public class ProductsControllerTests
{
    private readonly Mock<IProductRepository> _mockRepo;
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        _mockRepo = new Mock<IProductRepository>();
        _controller = new ProductsController(_mockRepo.Object);
    }

    [Fact]
    public void GetAll_ReturnsOkWithProducts()
    {
        var products = new List<Product>
        {
            new() { Id = 1, Name = "A", Price = 100 },
            new() { Id = 2, Name = "B", Price = 200 }
        };
        _mockRepo.Setup(r => r.GetAll()).Returns(products);

        var result = _controller.GetAll();

        var okResult = Assert.IsType<OkObjectResult>(result);
        var returned = Assert.IsAssignableFrom<IEnumerable<Product>>(okResult.Value);
        Assert.Equal(2, returned.Count());
    }

    [Fact]
    public void GetById_ExistingId_ReturnsOk()
    {
        var product = new Product { Id = 1, Name = "A", Price = 100 };
        _mockRepo.Setup(r => r.GetById(1)).Returns(product);

        var result = _controller.GetById(1);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var returned = Assert.IsType<Product>(okResult.Value);
        Assert.Equal("A", returned.Name);
    }

    [Fact]
    public void GetById_NonExistingId_ReturnsNotFound()
    {
        _mockRepo.Setup(r => r.GetById(999)).Returns((Product?)null);

        var result = _controller.GetById(999);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public void Create_ValidProduct_ReturnsCreatedAtAction()
    {
        var product = new Product { Name = "New", Price = 500 };
        var created = new Product { Id = 10, Name = "New", Price = 500 };
        _mockRepo.Setup(r => r.Add(product)).Returns(created);

        var result = _controller.Create(product);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(_controller.GetById), createdResult.ActionName);
        var returned = Assert.IsType<Product>(createdResult.Value);
        Assert.Equal(10, returned.Id);
    }

    [Fact]
    public void Create_EmptyName_ReturnsBadRequest()
    {
        var product = new Product { Name = "", Price = 100 };

        var result = _controller.Create(product);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void Create_ZeroPrice_ReturnsBadRequest()
    {
        var product = new Product { Name = "A", Price = 0 };

        var result = _controller.Create(product);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void Create_NegativePrice_ReturnsBadRequest()
    {
        var product = new Product { Name = "A", Price = -50 };

        var result = _controller.Create(product);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void Update_ExistingProduct_ReturnsNoContent()
    {
        var product = new Product { Name = "Updated", Price = 999 };
        _mockRepo.Setup(r => r.Update(1, product)).Returns(true);

        var result = _controller.Update(1, product);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public void Update_NonExistingProduct_ReturnsNotFound()
    {
        var product = new Product { Name = "Valid", Price = 100 };
        _mockRepo.Setup(r => r.Update(999, product)).Returns(false);

        var result = _controller.Update(999, product);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public void Delete_ExistingProduct_ReturnsNoContent()
    {
        _mockRepo.Setup(r => r.Delete(1)).Returns(true);

        var result = _controller.Delete(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public void Delete_NonExistingProduct_ReturnsNotFound()
    {
        _mockRepo.Setup(r => r.Delete(999)).Returns(false);

        var result = _controller.Delete(999);

        Assert.IsType<NotFoundObjectResult>(result);
    }
}
