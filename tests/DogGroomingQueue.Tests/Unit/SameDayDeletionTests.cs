using DogGroomingQueue.Application.Exceptions;
using DogGroomingQueue.Application.Services;
using DogGroomingQueue.Domain.Interfaces;
using Moq;

namespace DogGroomingQueue.Tests.Unit;

public class SameDayDeletionTests
{
    private readonly Mock<IAppointmentRepository> _mockAppointmentRepo;
    private readonly Mock<IHaircutTypeRepository> _mockHaircutTypeRepo;
    private readonly AppointmentService _service;

    public SameDayDeletionTests()
    {
        _mockAppointmentRepo = new Mock<IAppointmentRepository>();
        _mockHaircutTypeRepo = new Mock<IHaircutTypeRepository>();
        _service = new AppointmentService(_mockAppointmentRepo.Object, _mockHaircutTypeRepo.Object);
    }

    [Fact]
    public async Task DeleteAsync_SameDayAppointment_ThrowsBusinessRuleException()
    {
        // Arrange - stored procedure throws BusinessRuleException for same-day deletion
        _mockAppointmentRepo.Setup(r => r.DeleteViaStoredProcAsync(1, 1))
            .ThrowsAsync(new BusinessRuleException("Same-day appointments cannot be deleted"));

        // Act & Assert
        var ex = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _service.DeleteAsync(customerId: 1, appointmentId: 1));

        Assert.Contains("Same-day", ex.Message);
    }

    [Fact]
    public async Task DeleteAsync_PastAppointment_ThrowsBusinessRuleException()
    {
        // Arrange - stored procedure throws BusinessRuleException for past appointment
        _mockAppointmentRepo.Setup(r => r.DeleteViaStoredProcAsync(1, 1))
            .ThrowsAsync(new BusinessRuleException("Past appointments cannot be deleted"));

        // Act & Assert
        var ex = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _service.DeleteAsync(customerId: 1, appointmentId: 1));

        Assert.Contains("Past", ex.Message);
    }

    [Fact]
    public async Task DeleteAsync_FutureAppointment_Succeeds()
    {
        // Arrange - stored procedure completes successfully for future appointment
        _mockAppointmentRepo.Setup(r => r.DeleteViaStoredProcAsync(1, 1))
            .Returns(Task.CompletedTask);

        // Act - should not throw
        await _service.DeleteAsync(customerId: 1, appointmentId: 1);

        // Assert
        _mockAppointmentRepo.Verify(r => r.DeleteViaStoredProcAsync(1, 1), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NonExistentAppointment_ThrowsNotFoundException()
    {
        // Arrange - stored procedure throws NotFoundException
        _mockAppointmentRepo.Setup(r => r.DeleteViaStoredProcAsync(99, 1))
            .ThrowsAsync(new NotFoundException("Appointment not found"));

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.DeleteAsync(customerId: 1, appointmentId: 99));
    }
}
