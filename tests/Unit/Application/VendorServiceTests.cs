using CloudFin.VendorService.Api.Application;
using VendorApplicationService = CloudFin.VendorService.Api.Application.VendorService;
using CloudFin.VendorService.Api.Domain;
using CloudFin.VendorService.Api.Repositories;
using Microsoft.Extensions.Logging.Abstractions;

namespace CloudFin.VendorService.UnitTests.Application;

public sealed class VendorServiceTests
{
    [Fact]
    public async Task Create_normalizes_input_before_calling_repository()
    {
        var repository = new RecordingVendorRepository();
        var service = CreateService(repository);

        var created = await service.CreateAsync(
            "  vendor-1  ",
            "  Vendor One  ",
            "   ");

        var recorded = Assert.IsType<Vendor>(repository.CreatedVendor);
        Assert.Equal("vendor-1", recorded.Id);
        Assert.Equal("Vendor One", recorded.Name);
        Assert.Null(recorded.Address);
        Assert.Equal(recorded, created);
    }

    [Fact]
    public async Task GetById_normalizes_identifier()
    {
        var repository = new RecordingVendorRepository();
        var service = CreateService(repository);

        await service.GetByIdAsync("  vendor-1  ");

        Assert.Equal("vendor-1", repository.RequestedId);
    }

    [Fact]
    public async Task Delete_normalizes_identifier()
    {
        var repository = new RecordingVendorRepository();
        var service = CreateService(repository);

        await service.DeleteAsync("  vendor-1  ");

        Assert.Equal("vendor-1", repository.DeletedId);
    }

    private static VendorApplicationService CreateService(
        IVendorRepository repository)
    {
        return new VendorApplicationService(
            repository,
            NullLogger<VendorApplicationService>.Instance);
    }

    private sealed class RecordingVendorRepository : IVendorRepository
    {
        public Vendor? CreatedVendor { get; private set; }

        public string? RequestedId { get; private set; }

        public string? DeletedId { get; private set; }

        public Task<IReadOnlyList<Vendor>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<Vendor>>([]);
        }

        public Task<Vendor> GetByIdAsync(
            string id,
            CancellationToken cancellationToken = default)
        {
            RequestedId = id;
            return Task.FromResult(Vendor.Create(id, "Vendor", null));
        }

        public Task<Vendor> CreateAsync(
            Vendor vendor,
            CancellationToken cancellationToken = default)
        {
            CreatedVendor = vendor;
            return Task.FromResult(vendor);
        }

        public Task<Vendor> UpdateAsync(
            Vendor vendor,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(vendor);
        }

        public Task DeleteAsync(
            string id,
            CancellationToken cancellationToken = default)
        {
            DeletedId = id;
            return Task.CompletedTask;
        }
    }
}
