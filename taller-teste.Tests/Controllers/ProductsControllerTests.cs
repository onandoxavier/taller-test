using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Moq;
using taller_test.Controllers;
using taller_test.Model.Commands;
using taller_test.Model.Entities;
using taller_test.Model.Interfaces;

namespace taller_teste.Tests.Controllers;

public class ProductsControllerTests
{
    private readonly Mock<IProductService> _serviceMock;
    private readonly ProductsController _sut;

    public ProductsControllerTests()
    {
        _serviceMock = new Mock<IProductService>(MockBehavior.Strict);
        _sut = new ProductsController(_serviceMock.Object);
    }

    // -------- GET /api/products (GetAll) --------

    [Fact]
    public async Task GetAll_ShouldReturnOk_WithListFromService()
    {
        // Arrange
        var list = new List<Product>
            {
                new Product { Id = 1, Name = "A", Price = 10m },
                new Product { Id = 2, Name = "B", Price = 20m }
            };
        _serviceMock.Setup(s => s.GetAll()).ReturnsAsync(list);

        // Act
        var actionResult = await _sut.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
        Assert.Equal(200, ok.StatusCode);
                
        var value = Assert.IsAssignableFrom<List<Product>>(ok.Value);
        Assert.Same(list, value);

        _serviceMock.Verify(s => s.GetAll(), Times.Once);
        _serviceMock.VerifyNoOtherCalls();
    }

    // -------- POST /api/products (Create) --------    
    [Fact]
    public async Task Create_ShouldReturnCreatedAtRoute_WithResultFromService()
    {
        // Arrange
        var cmd = new CreateProductCommand { Name = "New", Price = 99.9m };
        var created = new Product { Id = 123, Name = "New", Price = 99.9m };

        _serviceMock
            .Setup(s => s.CreateProduct(It.Is<CreateProductCommand>(c => c.Name == "New" && c.Price == 99.9m)))
            .ReturnsAsync(created);

        // Act
        var result = await _sut.Create(cmd);

        // Assert
        var createdAt = Assert.IsType<CreatedAtRouteResult>(result);
        Assert.Equal(201, createdAt.StatusCode);
        Assert.Equal("GetProducts", createdAt.RouteName);

        Assert.NotNull(createdAt.RouteValues);
        Assert.True(createdAt.RouteValues.ContainsKey("id"));
        Assert.Equal(123, createdAt.RouteValues["id"]);

        var payload = Assert.IsType<Product>(createdAt.Value);
        Assert.Same(created, payload);

        _serviceMock.Verify(s => s.CreateProduct(It.IsAny<CreateProductCommand>()), Times.Once);
        _serviceMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Create_ShouldReturn400_WithNameRequiredMessage_WhenInvalid()
    {
        // Arrange
        var cmd = new CreateProductCommand { Name = "", Description = "x", Price = 10m };
        _sut.ModelState.AddModelError("Name", "The Name field is required.");

        // Act
        var result = await _sut.Create(cmd);

        // Assert - status 400
        var status = result as IStatusCodeActionResult;
        Assert.NotNull(status);
        Assert.Equal(400, status!.StatusCode);

        // Assert
        var bro = result as BadRequestObjectResult;
        Assert.NotNull(bro);
        Assert.Equal(400, bro!.StatusCode);

        var dictStringArray = bro.Value as IDictionary<string, string[]>;
        if (dictStringArray != null)
        {
            Assert.True(dictStringArray.ContainsKey("Name"));
            var nameErrors = dictStringArray["Name"];
            Assert.NotNull(nameErrors);
            Assert.Contains("The Name field is required.", nameErrors);
        }
        else
        {
            // Fallback: IDictionary<string, object> (SerializableError)
            var dictObject = bro.Value as IDictionary<string, object>;
            Assert.NotNull(dictObject);
            Assert.True(dictObject!.ContainsKey("Name"));

            var raw = dictObject["Name"];
            var nameErrors = raw as string[] ?? (raw as IEnumerable<string>)?.ToArray();
            Assert.NotNull(nameErrors);
            Assert.Contains("The Name field is required.", nameErrors!);
        }

        _serviceMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Create_ShouldReturn400_WithPriceGreaterThanZeroMessage_WhenInvalid()
    {
        // Arrange
        var cmd = new CreateProductCommand { Name = "Valid", Description = "x", Price = 0m };
        _sut.ModelState.AddModelError("Price", "The value must be greater than 0.");

        // Act
        var result = await _sut.Create(cmd);

        // Assert - status 400
        var status = result as IStatusCodeActionResult;
        Assert.NotNull(status);
        Assert.Equal(400, status!.StatusCode);

        var bro = result as BadRequestObjectResult;
        Assert.NotNull(bro);
        Assert.Equal(400, bro!.StatusCode);

        var dictStringArray = bro.Value as IDictionary<string, string[]>;
        if (dictStringArray != null)
        {
            Assert.True(dictStringArray.ContainsKey("Price"));
            var priceErrors = dictStringArray["Price"];
            Assert.NotNull(priceErrors);
            Assert.Contains("The value must be greater than 0.", priceErrors);
        }
        else
        {
            // Fallback: IDictionary<string, object>
            var dictObject = bro.Value as IDictionary<string, object>;
            Assert.NotNull(dictObject);
            Assert.True(dictObject!.ContainsKey("Price"));

            var raw = dictObject["Price"];
            var priceErrors = raw as string[] ?? (raw as IEnumerable<string>)?.ToArray();
            Assert.NotNull(priceErrors);
            Assert.Contains("The value must be greater than 0.", priceErrors!);
        }

        _serviceMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Create_ShouldReturn400_WithMultipleMessages_WhenInvalid()
    {
        // Arrange
        var cmd = new CreateProductCommand { Name = "", Description = "x", Price = -5m };
        _sut.ModelState.AddModelError("Name", "The Name field is required.");
        _sut.ModelState.AddModelError("Price", "The value must be greater than 0.");

        // Act
        var result = await _sut.Create(cmd);

        // Assert - status 400
        var status = result as IStatusCodeActionResult;
        Assert.NotNull(status);
        Assert.Equal(400, status!.StatusCode);

        var bro = result as BadRequestObjectResult;
        Assert.NotNull(bro);
        Assert.Equal(400, bro!.StatusCode);

        var dictStringArray = bro.Value as IDictionary<string, string[]>;
        if (dictStringArray != null)
        {
            Assert.True(dictStringArray.ContainsKey("Name"));
            Assert.True(dictStringArray.ContainsKey("Price"));
            Assert.Contains("The Name field is required.", dictStringArray["Name"]);
            Assert.Contains("The value must be greater than 0.", dictStringArray["Price"]);
        }
        else
        {
            // Fallback: IDictionary<string, object>
            var dictObject = bro.Value as IDictionary<string, object>;
            Assert.NotNull(dictObject);
            Assert.True(dictObject!.ContainsKey("Name"));
            Assert.True(dictObject.ContainsKey("Price"));

            var nameRaw = dictObject["Name"];
            var priceRaw = dictObject["Price"];

            var nameErrors = nameRaw as string[] ?? (nameRaw as IEnumerable<string>)?.ToArray();
            var priceErrors = priceRaw as string[] ?? (priceRaw as IEnumerable<string>)?.ToArray();

            Assert.NotNull(nameErrors);
            Assert.NotNull(priceErrors);

            Assert.Contains("The Name field is required.", nameErrors!);
            Assert.Contains("The value must be greater than 0.", priceErrors!);
        }

        _serviceMock.VerifyNoOtherCalls();
    }
}
