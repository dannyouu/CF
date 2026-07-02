using CloudFin.VendorService.Api.Domain;
using CloudFin.VendorService.Api.Exceptions;
using CloudFin.VendorService.Api.Repositories;
using Microsoft.Extensions.Logging.Abstractions;
using SqlServerLoader;

namespace CloudFin.VendorService.UnitTests.Repositories;

public sealed class SqlServerVendorRepositoryTests
{
    [Fact]
    public async Task Crud_round_trip_maps_trader_to_unified_vendor()
    {
        using var repository = CreateRepository(
            "server",
            "userid",
            "password");
        var id = $"sql-{Guid.NewGuid():N}";

        var created = await repository.CreateAsync(
            Vendor.Create(id, "SQL Vendor", "Sofia"));
        var loaded = await repository.GetByIdAsync(id);
        var updated = await repository.UpdateAsync(
            Vendor.Create(id, "Updated SQL Vendor", "Varna"));
        await repository.DeleteAsync(id);

        Assert.Equal(created, loaded);
        Assert.Equal("Updated SQL Vendor", updated.Name);
        Assert.Equal("Varna", updated.Address);
        await Assert.ThrowsAsync<VendorNotFoundException>(
            () => repository.GetByIdAsync(id));
    }

    [Fact]
    public async Task Create_translates_duplicate_trader_to_conflict()
    {
        using var repository = CreateRepository(
            "server",
            "userid",
            "password");

        await Assert.ThrowsAsync<VendorConflictException>(
            () => repository.CreateAsync(
                Vendor.Create("sql1", "Duplicate", null)));
    }

    [Fact]
    public async Task Invalid_connection_is_reported_as_data_source_error()
    {
        using var repository = CreateRepository(
            "wrong",
            "wrong",
            "wrong");

        await Assert.ThrowsAsync<VendorDataSourceException>(
            () => repository.GetAllAsync());
    }

    private static SqlServerVendorRepository CreateRepository(
        string server,
        string userId,
        string password)
    {
        return new SqlServerVendorRepository(
            new DataLoader(server, userId, password),
            NullLogger<SqlServerVendorRepository>.Instance);
    }
}
