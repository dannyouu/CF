using CloudFin.VendorService.Api.Domain;

namespace CloudFin.VendorService.Api.Application;

public interface IVendorService
{
    Task<IReadOnlyList<Vendor>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Vendor> GetByIdAsync(
        string id,
        CancellationToken cancellationToken = default);

    Task<Vendor> CreateAsync(
        string id,
        string name,
        string? address,
        CancellationToken cancellationToken = default);

    Task<Vendor> UpdateAsync(
        string id,
        string name,
        string? address,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        string id,
        CancellationToken cancellationToken = default);
}
