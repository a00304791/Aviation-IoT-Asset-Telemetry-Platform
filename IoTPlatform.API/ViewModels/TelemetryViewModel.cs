using System.ComponentModel.DataAnnotations;

namespace IoTPlatform.API.ViewModels;

public class TelemetryViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Select a device.")]
    [Range(1, int.MaxValue)]
    public int DeviceAssetId { get; set; }

    [Required(ErrorMessage = "Select a metric type.")]
    public string MetricType { get; set; } = string.Empty;

    public decimal Value { get; set; }

    [Required(ErrorMessage = "Unit is required.")]
    public string Unit { get; set; } = string.Empty;

    public DateTime RecordedAt { get; set; }

    public string DeviceName { get; set; } = string.Empty;
}
