using IoTPlatform.Application.Interfaces;
using IoTPlatform.Domain.Entities;
using IoTPlatform.Domain.ValueObjects;
using Microsoft.AspNetCore.Mvc;

namespace IoTPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DeviceAssetsController : ControllerBase
{
    private readonly IDeviceAssetRepository _repository;

    public DeviceAssetsController(IDeviceAssetRepository repository)
    {
        _repository = repository;
    }

    // GET: api/DeviceAssets
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var assets = await _repository.GetAllAsync();

        return Ok(assets);
    }

    // GET: api/DeviceAssets/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var asset = await _repository.GetByIdAsync(id);

        if (asset == null)
            return NotFound();

        return Ok(asset);
    }

    // POST: api/DeviceAssets
    [HttpPost]
    public async Task<IActionResult> Create(CreateDeviceAssetRequest request)
    {
        var serialNumber = new SerialNumber(request.SerialNumber);

        var operatingRange = new OperatingRange(
            request.MinimumTemperature,
            request.MaximumTemperature);

        var asset = new DeviceAsset(
            serialNumber,
            request.Name,
            request.ComponentType,
            operatingRange);

        await _repository.AddAsync(asset);

        return Ok(asset);
    }

    // DELETE: api/DeviceAssets/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var asset = await _repository.GetByIdAsync(id);

        if (asset == null)
            return NotFound();

        await _repository.DeleteAsync(id);

        return NoContent();
    }
}

public class CreateDeviceAssetRequest
{
    public string SerialNumber { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string ComponentType { get; set; } = string.Empty;

    public decimal MinimumTemperature { get; set; }

    public decimal MaximumTemperature { get; set; }
}