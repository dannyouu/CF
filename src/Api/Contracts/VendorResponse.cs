namespace CloudFin.VendorService.Api.Contracts;

public sealed record VendorResponse(
    string Id,
    string Name,
    string? Address);
