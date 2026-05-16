using DogGroomingQueue.Application.DTOs.Requests;
using DogGroomingQueue.Application.Exceptions;
using DogGroomingQueue.Application.Services;
using DogGroomingQueue.Domain.Entities;
using DogGroomingQueue.Domain.Interfaces;
using Moq;

namespace DogGroomingQueue.Tests.Unit;

public class OwnershipValidationTests
{
    private readonly Mock<IAppointmentRepository> _mockAppointmentRepo;
    private readonly Mock<IHaircutTypeRepository> _mockHaircutTypeRepo;
    private readonly AppointmentService _service;

    public OwnershipValidationTests()
    {
        _mockAppointmentRepo = new Mock<IAppointmentRepository>();
        _mockHaircutTypeRepo = new Mock<IHaircutTypeRepository>();
        _service = new AppointmentService(_mockAppointmentRepo.Object, _mockHaircutTypeRepo.Object);
    }

    [Fact]
    public async Task EditAsync_OtherCustomersAppointment_ThrowsForbiddenException()
    {
        // Arrange
        var appointment = new Appointment
        {
            Id = 1,
            CustomerId = 99, // belongs to customer 99
            HaircutTypeId = 1,
            ScheduledAt = DateTime.UtcNow.AddDays(5)
        };

        _mockAppointmentRepo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(appointment);

        var request = new EditAppointmentRequest
        {
            ScheduledAt = DateTime.UtcNow.AddDays(10)
        };

        // Act & Assert - customer 1 tries to edit customer 99's appointment
        await Assert.ThrowsAsync<ForbiddenException>(
            () => _service.EditAsync(customerId: 1, appointmentId: 1, request));
    }

    [Fact]
    public async Task EditAsync_OwnAppointment_Succeeds()
    {
        // Arrange
        var appointment = new Appointment
        {
            Id = 1,
            CustomerId = 1,
            HaircutTypeId = 1,
            ScheduledAt = DateTime.UtcNow.AddDays(5),
            CreatedAt = DateTime.UtcNow.AddDays(-1)
        };

        _mockAppointmentRepo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(appointment);
        _mockHaircutTypeRepo.Setup(r => r.ExistsAsync(2))
            .ReturnsAsync(true);

        var request = new EditAppointmentRequest
        {
            HaircutTypeId = 2
        };

        // Act
        var result = await _service.EditAsync(customerId: 1, appointmentId: 1, request);

        // Assert
        Assert.Equal(1, result.Id);
        Assert.Equal(2, result.HaircutTypeId);
        _mockAppointmentRepo.Verify(r => r.UpdateAsync(It.IsAny<Appointment>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_OtherCustomersAppointment_ThrowsForbiddenException()
    {
        // Arrange - stored procedure throws ForbiddenException when ownership check fails
        _mockAppointmentRepo.Setup(r => r.DeleteViaStoredProcAsync(1, 1))
            .ThrowsAsync(new ForbiddenException("You do not own this appointment"));

        // Act & Assert
        await Assert.ThrowsAsync<ForbiddenException>(
            () => _service.DeleteAsync(customerId: 1, appointmentId: 1));
    }
}
