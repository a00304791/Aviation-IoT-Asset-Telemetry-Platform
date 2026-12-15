using System.ComponentModel.DataAnnotations;

namespace IoTPlatform.API.ViewModels;

public class DeviceAssetViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Serial number is required.")]
    [RegularExpression(
        @"^[A-Z]{3}-[0-9]{5}$",
        ErrorMessage = "Use the format AAA-12345.")]
    public string SerialNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Asset name is required.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Component type is required.")]
    public string ComponentType { get; set; } = string.Empty;

    [Range(0.01, 1000)]
    public decimal MinimumTemperature { get; set; }

    [Range(0.01, 1000)]
    public decimal MaximumTemperature { get; set; }

    public string Status { get; set; } = string.Empty;
}
