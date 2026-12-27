namespace Business.Domain.ValueObjects;

public readonly record struct Location
{
    public string City { get; }

    public string Street { get; }

    public string PostalCode { get; }

    public string HouseNumber { get; }

    public string? LocationDescription { get; } = null;

    public Location(string city, string street, 
        string postalCode, string houseNumber, string? locationDescription)
    {
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City cannot be empty.", nameof(city));

        if (string.IsNullOrWhiteSpace(postalCode))
            throw new ArgumentException("Postal code cannot be empty.", nameof(postalCode));

        if (string.IsNullOrWhiteSpace(street))
            throw new ArgumentException("Street cannot be empty.", nameof(street));

        if(string.IsNullOrWhiteSpace(houseNumber))
            throw new ArgumentException("House number cannot be empty.", nameof(houseNumber));

        City = city.Trim();
        Street = street.Trim();
        PostalCode = postalCode.Trim();
        HouseNumber = houseNumber;
        LocationDescription = locationDescription;
    }

    public static Location Create(string city, string street, string postalCode, string houseNumber, string? locationDescription) 
        => new(city, street, postalCode, houseNumber, locationDescription);
    
    public string From() => $"{Street}, {City}";

    public override string ToString() => $"{Street}, {City}";
}
