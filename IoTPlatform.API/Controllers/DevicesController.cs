using IoTPlatform.API.ViewModels;
using IoTPlatform.Application.Interfaces;
using IoTPlatform.Domain.Entities;
using IoTPlatform.Domain.ValueObjects;
using Microsoft.AspNetCore.Mvc;

namespace IoTPlatform.API.Controllers;

public class DevicesController : Controller
{
    private readonly IDeviceAssetRepository _repository;

    public DevicesController(IDeviceAssetRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index()
    {
        var devices = await _repository.GetAllAsync();

        var model = devices.Select(device => new DeviceAssetViewModel
        {
            Id = device.Id,
            SerialNumber = device.SerialNumber.Value,
            Name = device.Name,
            ComponentType = device.ComponentType,
            MinimumTemperature = device.OperatingTemperatureRange.Minimum,
            MaximumTemperature = device.OperatingTemperatureRange.Maximum,
            Status = device.Status.ToString()
        }).ToList();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DeviceAssetViewModel model)
    {
        if (model.MaximumTemperature <= model.MinimumTemperature)
        {
            ModelState.AddModelError(
                nameof(model.MaximumTemperature),
                "Maximum temperature must be greater than minimum temperature.");
        }

        if (!ModelState.IsValid)
        {
            var devices = await _repository.GetAllAsync();

            var existingDevices = devices.Select(device => new DeviceAssetViewModel
            {
                Id = device.Id,
                SerialNumber = device.SerialNumber.Value,
                Name = device.Name,
                ComponentType = device.ComponentType,
                MinimumTemperature = device.OperatingTemperatureRange.Minimum,
                MaximumTemperature = device.OperatingTemperatureRange.Maximum,
                Status = device.Status.ToString()
            }).ToList();

            ViewData["FormErrors"] = true;
            ViewData["NewDevice"] = model;

            return View("Index", existingDevices);
        }

        try
        {
            var serialNumber = new SerialNumber(model.SerialNumber);

            var operatingRange = new OperatingRange(
                model.MinimumTemperature,
                model.MaximumTemperature);

            var device = new DeviceAsset(
                serialNumber,
                model.Name,
                model.ComponentType,
                operatingRange);

            await _repository.AddAsync(device);

            TempData["SuccessMessage"] = "Device registered successfully!";
        }
        catch (Exception ex) when (
            ex is ArgumentException ||
            ex is IoTPlatform.Domain.Exceptions.DomainException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

            var devices = await _repository.GetAllAsync();

            var existingDevices = devices.Select(device => new DeviceAssetViewModel
            {
                Id = device.Id,
                SerialNumber = device.SerialNumber.Value,
                Name = device.Name,
                ComponentType = device.ComponentType,
                MinimumTemperature = device.OperatingTemperatureRange.Minimum,
                MaximumTemperature = device.OperatingTemperatureRange.Maximum,
                Status = device.Status.ToString()
            }).ToList();

            ViewData["NewDevice"] = model;

            return View("Index", existingDevices);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var device = await _repository.GetByIdAsync(id);

        if (device == null)
        {
            return NotFound();
        }

        await _repository.DeleteAsync(id);

        TempData["SuccessMessage"] = "Device deleted successfully!";

        return RedirectToAction(nameof(Index));
    }
}
