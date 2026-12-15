using System.ComponentModel.DataAnnotations;

namespace IoTPlatform.API.ViewModels;

public class AlertRuleViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Select a device.")]
    [Range(1, int.MaxValue)]
    public int DeviceAssetId { get; set; }

    [Required(ErrorMessage = "Alert name is required.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Select a metric type.")]
    public string MetricType { get; set; } = string.Empty;

    [Range(0.01, 100000)]
    public decimal MinimumThreshold { get; set; }

    [Range(0.01, 100000)]
    public decimal MaximumThreshold { get; set; }

    public bool IsEnabled { get; set; }

    public string DeviceName { get; set; } = string.Empty;
}
