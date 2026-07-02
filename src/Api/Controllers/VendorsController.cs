using CloudFin.VendorService.Api.Application;
using CloudFin.VendorService.Api.Contracts;
using CloudFin.VendorService.Api.Domain;
using Microsoft.AspNetCore.Mvc;

namespace CloudFin.VendorService.Api.Controllers;

[ApiController]
[Route("api/vendors")]
public sealed class VendorsController : ControllerBase
{
    private readonly IVendorService _vendorService;

    public VendorsController(IVendorService vendorService)
    {
        _vendorService = vendorService;
    }

    /// <summary>
    /// Returns all vendors from the loader selected in configuration.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<VendorResponse>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<IReadOnlyList<VendorResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var vendors = await _vendorService.GetAllAsync(cancellationToken);
        return Ok(vendors.Select(Map).ToList());
    }

    /// <summary>
    /// Returns one vendor by identifier.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(VendorResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<VendorResponse>> GetById(
        string id,
        CancellationToken cancellationToken)
    {
        var vendor = await _vendorService.GetByIdAsync(id, cancellationToken);
        return Ok(Map(vendor));
    }

    /// <summary>
    /// Creates a vendor through the selected loader.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(VendorResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<VendorResponse>> Create(
        [FromBody] CreateVendorRequest request,
        CancellationToken cancellationToken)
    {
        var created = await _vendorService.CreateAsync(
            request.Id,
            request.Name,
            request.Address,
            cancellationToken);

        var response = Map(created);

        return CreatedAtAction(
            nameof(GetById),
            new { id = response.Id },
            response);
    }

    /// <summary>
    /// Updates an existing vendor through the selected loader.
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(VendorResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<VendorResponse>> Update(
        string id,
        [FromBody] UpdateVendorRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _vendorService.UpdateAsync(
            id,
            request.Name,
            request.Address,
            cancellationToken);

        return Ok(Map(updated));
    }

    /// <summary>
    /// Deletes a vendor through the selected loader.
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Delete(
        string id,
        CancellationToken cancellationToken)
    {
        await _vendorService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    private static VendorResponse Map(Vendor vendor)
    {
        return new VendorResponse(
            vendor.Id,
            vendor.Name,
            vendor.Address);
    }
}
