using IoTPlatform.API.ViewModels;
using IoTPlatform.Application.Interfaces;
using IoTPlatform.Domain.Entities;
using IoTPlatform.Domain.ValueObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace IoTPlatform.API.Controllers;

public class AlertRulesPageController : Controller
{
    private readonly IAlertRuleRepository _alertRuleRepository;
    private readonly IDeviceAssetRepository _deviceRepository;

    public AlertRulesPageController(
        IAlertRuleRepository alertRuleRepository,
        IDeviceAssetRepository deviceRepository)
    {
        _alertRuleRepository = alertRuleRepository;
        _deviceRepository = deviceRepository;
    }

    public async Task<IActionResult> Index()
    {
        var model = await BuildPageAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AlertRulesPageViewModel model)
    {
        var rule = model.NewAlertRule;

        if (!Enum.TryParse<TelemetryMetricType>(
                rule.MetricType, true, out var metricType) ||
            !Enum.IsDefined(metricType))
        {
            ModelState.AddModelError(
                "NewAlertRule.MetricType",
                "Select a valid telemetry metric type.");
        }

        if (rule.MaximumThreshold <= rule.MinimumThreshold)
        {
            ModelState.AddModelError(
                "NewAlertRule.MaximumThreshold",
                "Maximum threshold must be greater than minimum threshold.");
        }

        var device = await _deviceRepository.GetByIdAsync(
            rule.DeviceAssetId);

        if (device == null)
        {
            ModelState.AddModelError(
                "NewAlertRule.DeviceAssetId",
                "The selected device does not exist.");
        }

        if (!ModelState.IsValid)
        {
            var invalidPage = await BuildPageAsync(rule);
            return View("Index", invalidPage);
        }

        try
        {
            var thresholdRange = new OperatingRange(
                rule.MinimumThreshold,
                rule.MaximumThreshold);

            var alertRule = new AlertRule(
                rule.DeviceAssetId,
                rule.Name,
                metricType,
                thresholdRange);

            await _alertRuleRepository.AddAsync(alertRule);

            TempData["SuccessMessage"] =
                "Alert rule created successfully!";

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (
            ex is ArgumentException ||
            ex is IoTPlatform.Domain.Exceptions.DomainException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

            var invalidPage = await BuildPageAsync(rule);
            return View("Index", invalidPage);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enable(int id)
    {
        var rule = await _alertRuleRepository.GetByIdAsync(id);

        if (rule == null)
        {
            return NotFound();
        }

        rule.Enable();

        await _alertRuleRepository.UpdateAsync(rule);

        TempData["SuccessMessage"] =
            "Alert rule enabled successfully!";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Disable(int id)
    {
        var rule = await _alertRuleRepository.GetByIdAsync(id);

        if (rule == null)
        {
            return NotFound();
        }

        rule.Disable();

        await _alertRuleRepository.UpdateAsync(rule);

        TempData["SuccessMessage"] =
            "Alert rule disabled successfully!";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var rule = await _alertRuleRepository.GetByIdAsync(id);

        if (rule == null)
        {
            return NotFound();
        }

        await _alertRuleRepository.DeleteAsync(id);

        TempData["SuccessMessage"] =
            "Alert rule deleted successfully!";

        return RedirectToAction(nameof(Index));
    }

    private async Task<AlertRulesPageViewModel> BuildPageAsync(
        AlertRuleViewModel? newRule = null)
    {
        var rules = await _alertRuleRepository.GetAllAsync();
        var devices = await _deviceRepository.GetAllAsync();

        var deviceNames = devices.ToDictionary(
            device => device.Id,
            device => device.Name);

        return new AlertRulesPageViewModel
        {
            NewAlertRule = newRule ?? new AlertRuleViewModel(),

            Devices = devices.Select(device => new SelectListItem
            {
                Text = $"{device.Name} ({device.SerialNumber.Value})",
                Value = device.Id.ToString()
            }).ToList(),

            AlertRules = rules.Select(rule => new AlertRuleViewModel
            {
                Id = rule.Id,
                DeviceAssetId = rule.DeviceAssetId,
                DeviceName = deviceNames.GetValueOrDefault(
                    rule.DeviceAssetId, "Unknown device"),
                Name = rule.Name,
                MetricType = rule.MetricType.ToString(),
                MinimumThreshold = rule.ThresholdRange.Minimum,
                MaximumThreshold = rule.ThresholdRange.Maximum,
                IsEnabled = rule.IsEnabled
            }).ToList()
        };
    }
}
