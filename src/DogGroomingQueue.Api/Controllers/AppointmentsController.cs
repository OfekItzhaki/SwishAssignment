using System.Security.Claims;
using DogGroomingQueue.Application.DTOs.Requests;
using DogGroomingQueue.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DogGroomingQueue.Api.Controllers;

[ApiController]
[Route("api/appointments")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync(
        [FromQuery] string? customerName,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        var appointments = await _appointmentService.GetAllAsync(customerName, fromDate, toDate);
        return Ok(appointments);
    }

    [HttpGet("{id:int}", Name = "GetAppointmentById")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var appointment = await _appointmentService.GetByIdAsync(id);
        return Ok(appointment);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CreateAppointmentRequest request)
    {
        var customerId = GetCustomerId();
        var appointment = await _appointmentService.CreateAsync(customerId, request);
        return CreatedAtRoute("GetAppointmentById", new { id = appointment.Id }, appointment);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> EditAsync(int id, [FromBody] EditAppointmentRequest request)
    {
        var customerId = GetCustomerId();
        var appointment = await _appointmentService.EditAsync(customerId, id, request);
        return Ok(appointment);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var customerId = GetCustomerId();
        await _appointmentService.DeleteAsync(customerId, id);
        return NoContent();
    }

    private int GetCustomerId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier);
        return int.Parse(claim!.Value);
    }
}
