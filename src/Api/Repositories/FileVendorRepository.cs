using CloudFin.VendorService.Api.Domain;
using FileLoader;

namespace CloudFin.VendorService.Api.Repositories;

public sealed class FileVendorRepository : IVendorRepository, IDisposable
{
    private readonly Loader _loader;
    private readonly ILogger<FileVendorRepository> _logger;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public FileVendorRepository(
        Loader loader,
        ILogger<FileVendorRepository> logger)
    {
        _loader = loader;
        _logger = logger;
    }

    public async Task<IReadOnlyList<Vendor>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            _logger.LogDebug("Reading vendors through FileLoader.");

            return _loader
                .LoadSuppliers()
                .Select(Map)
                .ToList();
        }
        catch (ApiException exception)
        {
            throw FileLoaderExceptionTranslator.Translate(exception);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<Vendor> GetByIdAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            return Map(_loader.LoadSupplier(id));
        }
        catch (ApiException exception)
        {
            throw FileLoaderExceptionTranslator.Translate(exception);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<Vendor> CreateAsync(
        Vendor vendor,
        CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            var supplier = Map(vendor);
            _loader.InsertSupplier(supplier);
            return Map(supplier);
        }
        catch (ApiException exception)
        {
            throw FileLoaderExceptionTranslator.Translate(exception);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<Vendor> UpdateAsync(
        Vendor vendor,
        CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            _loader.UpdateSupplier(Map(vendor));
            return Map(_loader.LoadSupplier(vendor.Id));
        }
        catch (ApiException exception)
        {
            throw FileLoaderExceptionTranslator.Translate(exception);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task DeleteAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            _loader.DeleteSupplier(id);
        }
        catch (ApiException exception)
        {
            throw FileLoaderExceptionTranslator.Translate(exception);
        }
        finally
        {
            _gate.Release();
        }
    }

    public void Dispose()
    {
        _gate.Dispose();
    }

    private static Vendor Map(Supplier supplier)
    {
        return Vendor.Create(
            supplier.Id,
            supplier.Name,
            supplier.Address);
    }

    private static Supplier Map(Vendor vendor)
    {
        return new Supplier
        {
            Id = vendor.Id,
            Name = vendor.Name,
            Address = vendor.Address ?? string.Empty
        };
    }
}
