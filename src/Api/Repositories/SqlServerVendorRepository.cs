using CloudFin.VendorService.Api.Domain;
using SqlServerLoader;

namespace CloudFin.VendorService.Api.Repositories;

public sealed class SqlServerVendorRepository : IVendorRepository, IDisposable
{
    private readonly DataLoader _loader;
    private readonly ILogger<SqlServerVendorRepository> _logger;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public SqlServerVendorRepository(
        DataLoader loader,
        ILogger<SqlServerVendorRepository> logger)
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
            _logger.LogDebug("Reading vendors through SqlServerLoader.");

            var traders = await _loader.LoadTraders();
            return traders.Select(Map).ToList();
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            throw SqlServerLoaderExceptionTranslator.Translate(exception);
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
            return Map(await _loader.LoadTrader(id));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            throw SqlServerLoaderExceptionTranslator.Translate(exception);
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
            var trader = Map(vendor);
            await _loader.InsertTrader(trader);
            return Map(trader);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            throw SqlServerLoaderExceptionTranslator.Translate(exception);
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
            await _loader.UpdateTrader(Map(vendor));
            return Map(await _loader.LoadTrader(vendor.Id));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            throw SqlServerLoaderExceptionTranslator.Translate(exception);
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
            await _loader.DeleteTrader(id);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            throw SqlServerLoaderExceptionTranslator.Translate(exception);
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

    private static Vendor Map(Trader trader)
    {
        return Vendor.Create(
            trader.Code,
            trader.Description,
            trader.Street);
    }

    private static Trader Map(Vendor vendor)
    {
        return new Trader
        {
            Code = vendor.Id,
            Description = vendor.Name,
            Street = vendor.Address ?? string.Empty
        };
    }
}
