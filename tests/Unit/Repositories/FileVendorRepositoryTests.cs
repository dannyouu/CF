using CloudFin.VendorService.Api.Domain;
using CloudFin.VendorService.Api.Exceptions;
using CloudFin.VendorService.Api.Repositories;
using FileLoader;
using Microsoft.Extensions.Logging.Abstractions;

namespace CloudFin.VendorService.UnitTests.Repositories;

public sealed class FileVendorRepositoryTests
{
    [Fact]
    public async Task Crud_round_trip_maps_supplier_to_unified_vendor()
    {
        using var repository = CreateRepository("suppliers.txt");
        var id = $"file-{Guid.NewGuid():N}";

        var created = await repository.CreateAsync(
            Vendor.Create(id, "File Vendor", "Sofia"));
        var loaded = await repository.GetByIdAsync(id);
        var updated = await repository.UpdateAsync(
            Vendor.Create(id, "Updated File Vendor", "Plovdiv"));
        await repository.DeleteAsync(id);

        Assert.Equal(created, loaded);
        Assert.Equal("Updated File Vendor", updated.Name);
        Assert.Equal("Plovdiv", updated.Address);
        await Assert.ThrowsAsync<VendorNotFoundException>(
            () => repository.GetByIdAsync(id));
    }

    [Fact]
    public async Task Create_translates_duplicate_supplier_to_conflict()
    {
        using var repository = CreateRepository("suppliers.txt");

        await Assert.ThrowsAsync<VendorConflictException>(
            () => repository.CreateAsync(
                Vendor.Create("1", "Duplicate", null)));
    }

    [Fact]
    public async Task Invalid_file_path_is_reported_as_data_source_error()
    {
        using var repository = CreateRepository("missing.txt");

        await Assert.ThrowsAsync<VendorDataSourceException>(
            () => repository.GetAllAsync());
    }

    private static FileVendorRepository CreateRepository(string filePath)
    {
        return new FileVendorRepository(
            new Loader(filePath),
            NullLogger<FileVendorRepository>.Instance);
    }
}
