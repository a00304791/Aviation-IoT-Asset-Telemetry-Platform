using IoTPlatform.API.ViewModels;
using IoTPlatform.Application.Interfaces;
using IoTPlatform.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace IoTPlatform.API.Controllers;

public class DashboardController : Controller
{
    private readonly IDeviceAssetRepository _deviceRepository;
    private readonly ITelemetryMetricRepository _telemetryRepository;
    private readonly IAlertRuleRepository _alertRuleRepository;
    private readonly IMaintenanceLogRepository _maintenanceRepository;

    public DashboardController(
        IDeviceAssetRepository deviceRepository,
        ITelemetryMetricRepository telemetryRepository,
        IAlertRuleRepository alertRuleRepository,
        IMaintenanceLogRepository maintenanceRepository)
    {
        _deviceRepository = deviceRepository;
        _telemetryRepository = telemetryRepository;
        _alertRuleRepository = alertRuleRepository;
        _maintenanceRepository = maintenanceRepository;
    }

    public async Task<IActionResult> Index()
    {
        var devices = await _deviceRepository.GetAllAsync();
        var telemetry = await _telemetryRepository.GetAllAsync();
        var alertRules = await _alertRuleRepository.GetAllAsync();
        var maintenance = await _maintenanceRepository.GetAllAsync();

        var model = new DashboardViewModel
        {
            TotalDevices = devices.Count,
            ActiveDevices = devices.Count(
                device => device.Status == DeviceStatus.Active),
            DevicesUnderMaintenance = devices.Count(
                device => device.Status == DeviceStatus.UnderMaintenance),
            TotalTelemetryReadings = telemetry.Count,
            EnabledAlertRules = alertRules.Count(
                rule => rule.IsEnabled),
            TotalMaintenanceRecords = maintenance.Count
        };

        return View(model);
    }
}
