using CloudFin.VendorService.Api.Exceptions;

namespace CloudFin.VendorService.Api.Domain;

public sealed record Vendor
{
    public const int MaxIdLength = 100;
    public const int MaxNameLength = 200;
    public const int MaxAddressLength = 500;

    private Vendor(
        string id,
        string name,
        string? address)
    {
        Id = id;
        Name = name;
        Address = address;
    }

    public string Id { get; }

    public string Name { get; }

    public string? Address { get; }

    public static Vendor Create(
        string id,
        string name,
        string? address)
    {
        var normalizedId = NormalizeRequired(
            id,
            nameof(id),
            MaxIdLength);

        var normalizedName = NormalizeRequired(
            name,
            nameof(name),
            MaxNameLength);

        var normalizedAddress = NormalizeOptional(
            address,
            nameof(address),
            MaxAddressLength);

        return new Vendor(
            normalizedId,
            normalizedName,
            normalizedAddress);
    }

    public static string NormalizeId(string id)
    {
        return NormalizeRequired(
            id,
            nameof(id),
            MaxIdLength);
    }

    private static string NormalizeRequired(
        string? value,
        string fieldName,
        int maximumLength)
    {
        var normalized = value?.Trim();

        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new VendorValidationException(
                $"{fieldName} is required.");
        }

        if (normalized.Length > maximumLength)
        {
            throw new VendorValidationException(
                $"{fieldName} cannot exceed {maximumLength} characters.");
        }

        return normalized;
    }

    private static string? NormalizeOptional(
        string? value,
        string fieldName,
        int maximumLength)
    {
        var normalized = value?.Trim();

        if (string.IsNullOrWhiteSpace(normalized))
        {
            return null;
        }

        if (normalized.Length > maximumLength)
        {
            throw new VendorValidationException(
                $"{fieldName} cannot exceed {maximumLength} characters.");
        }

        return normalized;
    }
}
