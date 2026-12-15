using IoTPlatform.Application.Interfaces;
using IoTPlatform.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace IoTPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TelemetryMetricsController : ControllerBase
{
    private readonly ITelemetryMetricRepository _repository;

    public TelemetryMetricsController(ITelemetryMetricRepository repository)
    {
        _repository = repository;
    }

    // GET: api/TelemetryMetrics
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var metrics = await _repository.GetAllAsync();

        return Ok(metrics);
    }

    // GET: api/TelemetryMetrics/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var metric = await _repository.GetByIdAsync(id);

        if (metric == null)
            return NotFound();

        return Ok(metric);
    }

    // GET: api/TelemetryMetrics/device/5
    [HttpGet("device/{deviceAssetId}")]
    public async Task<IActionResult> GetByDeviceAssetId(int deviceAssetId)
    {
        var metrics = await _repository.GetByDeviceAssetIdAsync(deviceAssetId);

        return Ok(metrics);
    }

    // POST: api/TelemetryMetrics
    [HttpPost]
    public async Task<IActionResult> Create(CreateTelemetryMetricRequest request)
    {
        var metric = new TelemetryMetric(
            request.DeviceAssetId,
            request.MetricType,
            request.Value,
            request.Unit,
            request.RecordedAt);

        await _repository.AddAsync(metric);

        return Ok(metric);
    }

    // DELETE: api/TelemetryMetrics/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var metric = await _repository.GetByIdAsync(id);

        if (metric == null)
            return NotFound();

        await _repository.DeleteAsync(id);

        return NoContent();
    }
}

public class CreateTelemetryMetricRequest
{
    public int DeviceAssetId { get; set; }

    public TelemetryMetricType MetricType { get; set; }

    public decimal Value { get; set; }

    public string Unit { get; set; } = string.Empty;

    public DateTime RecordedAt { get; set; }
}