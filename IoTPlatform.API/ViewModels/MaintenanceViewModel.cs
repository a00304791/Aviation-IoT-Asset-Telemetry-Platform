using System.ComponentModel.DataAnnotations;

namespace IoTPlatform.API.ViewModels;

public class MaintenanceViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Select a device.")]
    [Range(1, int.MaxValue)]
    public int DeviceAssetId { get; set; }

    [Required(ErrorMessage = "Maintenance type is required.")]
    public string MaintenanceType { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Technician name is required.")]
    public string TechnicianName { get; set; } = string.Empty;

    public DateTime PerformedAt { get; set; }

    public string DeviceName { get; set; } = string.Empty;
}
