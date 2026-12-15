using IoTPlatform.API.ViewModels;
using IoTPlatform.Application.Interfaces;
using IoTPlatform.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace IoTPlatform.API.Controllers;

public class MaintenanceController : Controller
{
    private readonly IMaintenanceLogRepository _maintenanceRepository;
    private readonly IDeviceAssetRepository _deviceRepository;

    public MaintenanceController(
        IMaintenanceLogRepository maintenanceRepository,
        IDeviceAssetRepository deviceRepository)
    {
        _maintenanceRepository = maintenanceRepository;
        _deviceRepository = deviceRepository;
    }

    public async Task<IActionResult> Index()
    {
        var model = await BuildPageAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MaintenancePageViewModel model)
    {
        var record = model.NewRecord;

        if (record.PerformedAt == default ||
            record.PerformedAt < new DateTime(2025, 1, 1) ||
            record.PerformedAt >= new DateTime(2031, 1, 1))
        {
            ModelState.AddModelError(
                "NewRecord.PerformedAt",
                "Select a date between January 1, 2025 and December 31, 2030.");
        }

        var device = await _deviceRepository.GetByIdAsync(
            record.DeviceAssetId);

        if (device == null)
        {
            ModelState.AddModelError(
                "NewRecord.DeviceAssetId",
                "The selected device does not exist.");
        }

        if (!ModelState.IsValid)
        {
            var invalidPage = await BuildPageAsync(record);
            return View("Index", invalidPage);
        }

        try
        {
            var maintenance = new MaintenanceLog(
                record.DeviceAssetId,
                record.MaintenanceType,
                record.Description,
                record.PerformedAt,
                record.TechnicianName);

            await _maintenanceRepository.AddAsync(maintenance);

            TempData["SuccessMessage"] =
                "Maintenance record created successfully!";

            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

            var invalidPage = await BuildPageAsync(record);
            return View("Index", invalidPage);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var record = await _maintenanceRepository.GetByIdAsync(id);

        if (record == null)
        {
            return NotFound();
        }

        await _maintenanceRepository.DeleteAsync(id);

        TempData["SuccessMessage"] =
            "Maintenance record deleted successfully!";

        return RedirectToAction(nameof(Index));
    }

    private async Task<MaintenancePageViewModel> BuildPageAsync(
        MaintenanceViewModel? newRecord = null)
    {
        var records = await _maintenanceRepository.GetAllAsync();
        var devices = await _deviceRepository.GetAllAsync();

        var deviceNames = devices.ToDictionary(
            device => device.Id,
            device => device.Name);

        return new MaintenancePageViewModel
        {
            NewRecord = newRecord ?? new MaintenanceViewModel(),

            Devices = devices.Select(device => new SelectListItem
            {
                Text = $"{device.Name} ({device.SerialNumber.Value})",
                Value = device.Id.ToString()
            }).ToList(),

            Records = records
                .OrderByDescending(record => record.PerformedAt)
                .Select(record => new MaintenanceViewModel
                {
                    Id = record.Id,
                    DeviceAssetId = record.DeviceAssetId,
                    DeviceName = deviceNames.GetValueOrDefault(
                        record.DeviceAssetId, "Unknown device"),
                    MaintenanceType = record.MaintenanceType,
                    Description = record.Description,
                    TechnicianName = record.TechnicianName,
                    PerformedAt = record.PerformedAt
                }).ToList()
        };
    }
}
