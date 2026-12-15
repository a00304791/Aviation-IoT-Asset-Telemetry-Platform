using IoTPlatform.API.ViewModels;
using IoTPlatform.Application.Interfaces;
using IoTPlatform.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace IoTPlatform.API.Controllers;

public class TelemetryController : Controller
{
    private readonly ITelemetryMetricRepository _telemetryRepository;
    private readonly IDeviceAssetRepository _deviceRepository;

    public TelemetryController(
        ITelemetryMetricRepository telemetryRepository,
        IDeviceAssetRepository deviceRepository)
    {
        _telemetryRepository = telemetryRepository;
        _deviceRepository = deviceRepository;
    }

    public async Task<IActionResult> Index()
    {
        var model = await BuildPageAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TelemetryPageViewModel model)
    {
        var reading = model.NewReading;

        if (!Enum.TryParse<TelemetryMetricType>(
                reading.MetricType, true, out var metricType) ||
            !Enum.IsDefined(metricType))
        {
            ModelState.AddModelError(
                "NewReading.MetricType",
                "Select a valid telemetry metric type.");
        }

        var device = await _deviceRepository.GetByIdAsync(
            reading.DeviceAssetId);

        if (device == null)
        {
            ModelState.AddModelError(
                "NewReading.DeviceAssetId",
                "The selected device does not exist.");
        }

        if (!ModelState.IsValid)
        {
            var invalidPage = await BuildPageAsync(reading);
            return View("Index", invalidPage);
        }

        try
        {
            var telemetry = new TelemetryMetric(
                reading.DeviceAssetId,
                metricType,
                reading.Value,
                reading.Unit,
                DateTime.UtcNow);

            await _telemetryRepository.AddAsync(telemetry);

            TempData["SuccessMessage"] =
                "Telemetry reading recorded successfully!";

            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(
                string.Empty, ex.Message);

            var invalidPage = await BuildPageAsync(reading);
            return View("Index", invalidPage);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var reading = await _telemetryRepository.GetByIdAsync(id);

        if (reading == null)
        {
            return NotFound();
        }

        await _telemetryRepository.DeleteAsync(id);

        TempData["SuccessMessage"] =
            "Telemetry reading deleted successfully!";

        return RedirectToAction(nameof(Index));
    }

    private async Task<TelemetryPageViewModel> BuildPageAsync(
        TelemetryViewModel? newReading = null)
    {
        var readings = await _telemetryRepository.GetAllAsync();
        var devices = await _deviceRepository.GetAllAsync();

        var deviceNames = devices.ToDictionary(
            device => device.Id,
            device => device.Name);

        var model = new TelemetryPageViewModel
        {
            NewReading = newReading ?? new TelemetryViewModel(),

            Devices = devices.Select(device => new SelectListItem
            {
                Text = $"{device.Name} ({device.SerialNumber.Value})",
                Value = device.Id.ToString()
            }).ToList(),

            Readings = readings
                .OrderByDescending(reading => reading.RecordedAt)
                .Select(reading => new TelemetryViewModel
                {
                    Id = reading.Id,
                    DeviceAssetId = reading.DeviceAssetId,
                    DeviceName = deviceNames.GetValueOrDefault(
                        reading.DeviceAssetId, "Unknown device"),
                    MetricType = reading.MetricType.ToString(),
                    Value = reading.Value,
                    Unit = reading.Unit,
                    RecordedAt = reading.RecordedAt
                }).ToList()
        };

        return model;
    }
}
