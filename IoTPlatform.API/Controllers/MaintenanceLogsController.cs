using IoTPlatform.Application.Interfaces;
using IoTPlatform.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace IoTPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MaintenanceLogsController : ControllerBase
{
    private readonly IMaintenanceLogRepository _repository;

    public MaintenanceLogsController(
        IMaintenanceLogRepository repository)
    {
        _repository = repository;
    }

    // GET: api/MaintenanceLogs
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var logs = await _repository.GetAllAsync();

        return Ok(logs);
    }

    // GET: api/MaintenanceLogs/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var log = await _repository.GetByIdAsync(id);

        if (log == null)
            return NotFound();

        return Ok(log);
    }

    // GET: api/MaintenanceLogs/device/5
    [HttpGet("device/{deviceAssetId}")]
    public async Task<IActionResult> GetByDeviceAssetId(
        int deviceAssetId)
    {
        var logs = await _repository.GetByDeviceAssetIdAsync(
            deviceAssetId);

        return Ok(logs);
    }

    // POST: api/MaintenanceLogs
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateMaintenanceLogRequest request)
    {
        var log = new MaintenanceLog(
            request.DeviceAssetId,
            request.MaintenanceType,
            request.Description,
            request.PerformedAt,
            request.TechnicianName);

        await _repository.AddAsync(log);

        return Ok(log);
    }

    // DELETE: api/MaintenanceLogs/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var log = await _repository.GetByIdAsync(id);

        if (log == null)
            return NotFound();

        await _repository.DeleteAsync(id);

        return NoContent();
    }
}

public class CreateMaintenanceLogRequest
{
    public int DeviceAssetId { get; set; }

    public string MaintenanceType { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime PerformedAt { get; set; }

    public string TechnicianName { get; set; } = string.Empty;
}
