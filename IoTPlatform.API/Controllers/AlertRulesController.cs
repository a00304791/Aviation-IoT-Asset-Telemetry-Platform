using IoTPlatform.Application.Interfaces;
using IoTPlatform.Domain.Entities;
using IoTPlatform.Domain.ValueObjects;
using Microsoft.AspNetCore.Mvc;

namespace IoTPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlertRulesController : ControllerBase
{
    private readonly IAlertRuleRepository _repository;

    public AlertRulesController(IAlertRuleRepository repository)
    {
        _repository = repository;
    }

    // GET: api/AlertRules
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var rules = await _repository.GetAllAsync();

        return Ok(rules);
    }

    // GET: api/AlertRules/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var rule = await _repository.GetByIdAsync(id);

        if (rule == null)
            return NotFound();

        return Ok(rule);
    }

    // GET: api/AlertRules/device/5
    [HttpGet("device/{deviceAssetId}")]
    public async Task<IActionResult> GetByDeviceAssetId(int deviceAssetId)
    {
        var rules = await _repository.GetByDeviceAssetIdAsync(deviceAssetId);

        return Ok(rules);
    }

    // POST: api/AlertRules
    [HttpPost]
    public async Task<IActionResult> Create(CreateAlertRuleRequest request)
    {
        var thresholdRange = new OperatingRange(
            request.MinimumThreshold,
            request.MaximumThreshold);

        var rule = new AlertRule(
            request.DeviceAssetId,
            request.Name,
            request.MetricType,
            thresholdRange);

        await _repository.AddAsync(rule);

        return Ok(rule);
    }

    // PUT: api/AlertRules/5/enable
    [HttpPut("{id}/enable")]
    public async Task<IActionResult> Enable(int id)
    {
        var rule = await _repository.GetByIdAsync(id);

        if (rule == null)
            return NotFound();

        rule.Enable();

        await _repository.UpdateAsync(rule);

        return Ok(rule);
    }

    // PUT: api/AlertRules/5/disable
    [HttpPut("{id}/disable")]
    public async Task<IActionResult> Disable(int id)
    {
        var rule = await _repository.GetByIdAsync(id);

        if (rule == null)
            return NotFound();

        rule.Disable();

        await _repository.UpdateAsync(rule);

        return Ok(rule);
    }

    // DELETE: api/AlertRules/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var rule = await _repository.GetByIdAsync(id);

        if (rule == null)
            return NotFound();

        await _repository.DeleteAsync(id);

        return NoContent();
    }
}

public class CreateAlertRuleRequest
{
    public int DeviceAssetId { get; set; }

    public string Name { get; set; } = string.Empty;

    public TelemetryMetricType MetricType { get; set; }

    public decimal MinimumThreshold { get; set; }

    public decimal MaximumThreshold { get; set; }
}
