using System.Net;
using System.Net.Http.Json;
using DevicesSystem.Application.DTOs.Requests;
using DevicesSystem.Application.DTOs.Response;
using DevicesSystem.Application.Services;
using DevicesSystem.Domain.Enum;
using DevicesSystem.Exception;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Shouldly;

namespace Devices.UnitTests.Api;

public class DevicesApiTests
{
    [Fact]
    public async Task PostDevices_ReturnsCreated_AndPassesRequestToService()
    {
        using var factory = new DevicesApiFactory();
        using var client = factory.CreateClient();
        var request = new CreateDeviceRequest { Name = "Laptop", Brand = "Contoso" };

        var response = await client.PostAsJsonAsync("/Devices", request);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        factory.DeviceService.CreatedRequest!.Name.ShouldBe(request.Name);
        factory.DeviceService.CreatedRequest.Brand.ShouldBe(request.Brand);
    }

    [Fact]
    public async Task GetDevices_WithFilters_ReturnsOk_AndPassesFiltersToService()
    {
        using var factory = new DevicesApiFactory();
        using var client = factory.CreateClient();
        factory.DeviceService.Devices.Add(new DeviceResponse());

        var response = await client.GetAsync("/Devices?brand=Contoso&state=InUse");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        factory.DeviceService.LastBrand.ShouldBe("Contoso");
        factory.DeviceService.LastState.ShouldBe(DeviceState.InUse);
    }

    [Fact]
    public async Task GetDevices_WhenNoDevicesExist_ReturnsNoContent()
    {
        using var factory = new DevicesApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/Devices");

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task GetDeviceById_WhenDeviceExists_ReturnsOk_AndPassesIdToService()
    {
        using var factory = new DevicesApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/Devices/17");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        factory.DeviceService.LastDeviceId.ShouldBe(17);
    }

    [Fact]
    public async Task GetDeviceById_WhenDeviceDoesNotExist_ReturnsNotFound()
    {
        using var factory = new DevicesApiFactory();
        using var client = factory.CreateClient();
        factory.DeviceService.GetByIdException = new NotFoundException("Device not found.");

        var response = await client.GetAsync("/Devices/17");

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task PatchDevice_ReturnsOk_AndPassesIdAndRequestToService()
    {
        using var factory = new DevicesApiFactory();
        using var client = factory.CreateClient();
        var request = new UpdateDeviceRequest { Brand = "Contoso" };

        var response = await client.PatchAsJsonAsync("/Devices/17", request);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        factory.DeviceService.LastDeviceId.ShouldBe(17);
        factory.DeviceService.UpdatedRequest!.Brand.ShouldBe("Contoso");
    }

    [Fact]
    public async Task PatchDevice_WhenRequestIsInvalid_ReturnsBadRequest()
    {
        using var factory = new DevicesApiFactory();
        using var client = factory.CreateClient();
        factory.DeviceService.UpdateException = new ErrorOnValidationException(["At least one field is required."]);

        var response = await client.PatchAsJsonAsync("/Devices/17", new UpdateDeviceRequest());

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeleteDevice_WhenDeviceCanBeDeleted_ReturnsNoContent()
    {
        using var factory = new DevicesApiFactory();
        using var client = factory.CreateClient();

        var response = await client.DeleteAsync("/Devices/17");

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        factory.DeviceService.LastDeviceId.ShouldBe(17);
    }

    [Fact]
    public async Task DeleteDevice_WhenDeviceIsInUse_ReturnsConflict()
    {
        using var factory = new DevicesApiFactory();
        using var client = factory.CreateClient();
        factory.DeviceService.DeleteException = new DeviceDomainException("An in-use device cannot be deleted.");

        var response = await client.DeleteAsync("/Devices/17");

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
    }
}

internal sealed class DevicesApiFactory : WebApplicationFactory<Program>
{
    public FakeDeviceService DeviceService { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IDeviceService>();
            services.AddSingleton<IDeviceService>(DeviceService);
        });
    }
}

internal sealed class FakeDeviceService : IDeviceService
{
    public List<DeviceResponse> Devices { get; } = [];
    public CreateDeviceRequest? CreatedRequest { get; private set; }
    public UpdateDeviceRequest? UpdatedRequest { get; private set; }
    public string? LastBrand { get; private set; }
    public DeviceState? LastState { get; private set; }
    public int? LastDeviceId { get; private set; }
    public Exception? GetByIdException { get; set; }
    public Exception? UpdateException { get; set; }
    public Exception? DeleteException { get; set; }

    public Task<DeviceResponse> Create(CreateDeviceRequest request)
    {
        CreatedRequest = request;
        return Task.FromResult(new DeviceResponse());
    }

    public Task<List<DeviceResponse>> GetAll(string? brand, DeviceState? state)
    {
        LastBrand = brand;
        LastState = state;
        return Task.FromResult(Devices);
    }

    public Task<DeviceResponse> GetById(int id)
    {
        LastDeviceId = id;
        if (GetByIdException is not null)
            return Task.FromException<DeviceResponse>(GetByIdException);

        return Task.FromResult(new DeviceResponse());
    }

    public Task<DeviceResponse> Update(int id, UpdateDeviceRequest request)
    {
        LastDeviceId = id;
        UpdatedRequest = request;
        if (UpdateException is not null)
            return Task.FromException<DeviceResponse>(UpdateException);

        return Task.FromResult(new DeviceResponse());
    }

    public Task Delete(int id)
    {
        LastDeviceId = id;
        if (DeleteException is not null)
            return Task.FromException(DeleteException);

        return Task.CompletedTask;
    }
}
