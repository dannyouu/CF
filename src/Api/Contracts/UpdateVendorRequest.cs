using System.ComponentModel.DataAnnotations;
using CloudFin.VendorService.Api.Domain;

namespace CloudFin.VendorService.Api.Contracts;

public sealed class UpdateVendorRequest
{
    [Required]
    [StringLength(Vendor.MaxNameLength)]
    public string Name { get; init; } = string.Empty;

    [StringLength(Vendor.MaxAddressLength)]
    public string? Address { get; init; }
}
