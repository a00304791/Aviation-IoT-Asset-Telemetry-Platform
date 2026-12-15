using Microsoft.AspNetCore.Mvc.Rendering;

namespace IoTPlatform.API.ViewModels;

public class MaintenancePageViewModel
{
    public List<MaintenanceViewModel> Records { get; set; } = [];

    public MaintenanceViewModel NewRecord { get; set; } = new();

    public List<SelectListItem> Devices { get; set; } = [];
}
