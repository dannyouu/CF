using CloudFin.VendorService.Api.Domain;

namespace CloudFin.VendorService.Api.Repositories;

public interface IVendorRepository
{
    Task<IReadOnlyList<Vendor>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Vendor> GetByIdAsync(
        string id,
        CancellationToken cancellationToken = default);

    Task<Vendor> CreateAsync(
        Vendor vendor,
        CancellationToken cancellationToken = default);

    Task<Vendor> UpdateAsync(
        Vendor vendor,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        string id,
        CancellationToken cancellationToken = default);
}
