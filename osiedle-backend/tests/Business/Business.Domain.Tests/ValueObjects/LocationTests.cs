using Business.Domain.ValueObjects;

namespace Business.Domain.Tests.ValueObjects;

public class LocationTests
{
    [Fact]
    public void Create_WithValidData_ReturnsLocation()
    {
        var location = Location.Create("Warszawa", "ul. Główna 10", "00-001", "10", "Near the park");

        Assert.Equal("Warszawa", location.City);
        Assert.Equal("ul. Główna 10", location.Street);
        Assert.Equal("00-001", location.PostalCode);
        Assert.Equal("10", location.HouseNumber);
        Assert.Equal("Near the park", location.LocationDescription);
    }

    [Fact]
    public void Create_TrimsWhitespace()
    {
        var location = Location.Create("  Warszawa  ", "  ul. Główna 10  ", "  00-001  ", "10", null);

        Assert.Equal("Warszawa", location.City);
        Assert.Equal("ul. Główna 10", location.Street);
        Assert.Equal("00-001", location.PostalCode);
        Assert.Equal("10", location.HouseNumber);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithInvalidCity_ThrowsArgumentException(string? city)
    {
        Assert.Throws<ArgumentException>(() => Location.Create(city!, "ul. Główna 10", "00-001", "10", null));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithInvalidStreet_ThrowsArgumentException(string? street)
    {
        Assert.Throws<ArgumentException>(() => Location.Create("Warszawa", street!, "00-001", "10", null));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithInvalidPostalCode_ThrowsArgumentException(string? postalCode)
    {
        Assert.Throws<ArgumentException>(() => Location.Create("Warszawa", "ul. Główna 10", postalCode!, "10", null));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithInvalidHouseNumber_ThrowsArgumentException(string? houseNumber)
    {
        Assert.Throws<ArgumentException>(() => Location.Create("Warszawa", "ul. Główna 10", "00-001", houseNumber!, null));
    }

    [Fact]
    public void ToString_ReturnsFormattedAddress()
    {
        var location = Location.Create("Warszawa", "ul. Główna 10", "00-001", "10", null);

        Assert.Equal("ul. Główna 10, Warszawa", location.ToString());
    }
}
