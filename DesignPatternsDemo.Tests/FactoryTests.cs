using DesignPatternsDemo.Patterns.Factory;
using Xunit;

namespace DesignPatternsDemo.Tests.Factory;

public class FactoryTests
{
    [Theory]
    [InlineData("car")]
    [InlineData("motorcycle")]
    [InlineData("truck")]
    public void VehicleFactory_CreatedType_MatchesExpected(string type)
    {
        var vehicle = VehicleFactory.Create(type);

        Assert.NotNull(vehicle);
        Assert.Equal(type.ToLower(), vehicle.Name.ToLower());
    }

    [Fact]
    public void VehicleFactory_Car_Has4Wheels()
    {
        var car = VehicleFactory.Create("car");

        Assert.Equal(4, car.Wheels);
    }

    [Fact]
    public void VehicleFactory_Motorcycle_Has2Wheels()
    {
        var motorcycle = VehicleFactory.Create("motorcycle");

        Assert.Equal(2, motorcycle.Wheels);
    }

    [Fact]
    public void VehicleFactory_InvalidType_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => VehicleFactory.Create("spaceship"));
    }

    [Fact]
    public void VehicleFactory_CaseInsensitive()
    {
        var v1 = VehicleFactory.Create("Car");
        var v2 = VehicleFactory.Create("car");

        Assert.Equal(v1.Name, v2.Name);
    }

    [Fact]
    public void BadFactory_Car_ReturnsCar()
    {
        var car = BadFactory.CreateVehicle("car");

        Assert.IsType<Car>(car);
    }

    [Fact]
    public void BadFactory_InvalidType_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => BadFactory.CreateVehicle("invalid"));
    }

    [Fact]
    public void Vehicle_Vehicle_Describe_DoesNotThrow()
    {
        var vehicle = VehicleFactory.Create("car");

        var exception = Record.Exception(() => vehicle.Describe());

        Assert.Null(exception);
    }
}
