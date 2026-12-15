using Microsoft.AspNetCore.Mvc.Rendering;

namespace IoTPlatform.API.ViewModels;

public class TelemetryPageViewModel
{
    public List<TelemetryViewModel> Readings { get; set; } = [];

    public TelemetryViewModel NewReading { get; set; } = new();

    public List<SelectListItem> Devices { get; set; } = [];
}
