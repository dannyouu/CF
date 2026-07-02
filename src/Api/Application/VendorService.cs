using CloudFin.VendorService.Api.Domain;
using CloudFin.VendorService.Api.Repositories;

namespace CloudFin.VendorService.Api.Application;

public sealed class VendorService : IVendorService
{
    private readonly IVendorRepository _repository;
    private readonly ILogger<VendorService> _logger;

    public VendorService(
        IVendorRepository repository,
        ILogger<VendorService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public Task<IReadOnlyList<Vendor>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _repository.GetAllAsync(cancellationToken);
    }

    public Task<Vendor> GetByIdAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetByIdAsync(
            Vendor.NormalizeId(id),
            cancellationToken);
    }

    public async Task<Vendor> CreateAsync(
        string id,
        string name,
        string? address,
        CancellationToken cancellationToken = default)
    {
        var vendor = Vendor.Create(id, name, address);
        var created = await _repository.CreateAsync(vendor, cancellationToken);

        _logger.LogInformation(
            "Vendor {VendorId} was created.",
            created.Id);

        return created;
    }

    public async Task<Vendor> UpdateAsync(
        string id,
        string name,
        string? address,
        CancellationToken cancellationToken = default)
    {
        var vendor = Vendor.Create(id, name, address);
        var updated = await _repository.UpdateAsync(vendor, cancellationToken);

        _logger.LogInformation(
            "Vendor {VendorId} was updated.",
            updated.Id);

        return updated;
    }

    public async Task DeleteAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        var normalizedId = Vendor.NormalizeId(id);

        await _repository.DeleteAsync(normalizedId, cancellationToken);

        _logger.LogInformation(
            "Vendor {VendorId} was deleted.",
            normalizedId);
    }
}
