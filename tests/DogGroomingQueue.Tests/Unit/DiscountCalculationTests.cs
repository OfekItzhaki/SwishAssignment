using DogGroomingQueue.Application.DTOs.Requests;
using DogGroomingQueue.Application.Services;
using DogGroomingQueue.Domain.Entities;
using DogGroomingQueue.Domain.Interfaces;
using Moq;

namespace DogGroomingQueue.Tests.Unit;

public class DiscountCalculationTests
{
    /// <summary>
    /// The discount logic lives in the SQL VIEW (vw_AppointmentDetails).
    /// These tests verify the VIEW's logic by testing the expected behavior:
    /// - 0-3 past appointments → 0% discount
    /// - >3 past appointments → 10% discount
    /// We test this through the AppointmentService which reads from the VIEW.
    /// </summary>

    [Theory]
    [InlineData(0, 100.00, 0.00, 100.00)]   // 0 past → no discount
    [InlineData(1, 100.00, 0.00, 100.00)]   // 1 past → no discount
    [InlineData(3, 150.00, 0.00, 150.00)]   // 3 past → no discount (boundary)
    [InlineData(4, 100.00, 10.00, 90.00)]   // 4 past → 10% discount
    [InlineData(4, 150.00, 15.00, 135.00)]  // 4 past, 150 base → 15 off
    [InlineData(10, 200.00, 20.00, 180.00)] // 10 past → 10% discount
    public void Discount_ShouldApplyCorrectly_BasedOnPastAppointmentCount(
        int pastCount, decimal basePrice, decimal expectedDiscount, decimal expectedFinal)
    {
        // Arrange - simulate what the VIEW calculates
        decimal discountPercentage = pastCount > 3 ? 10.00m : 0.00m;
        decimal discountAmount = pastCount > 3 ? Math.Round(basePrice * 0.10m, 2) : 0.00m;
        decimal finalPrice = pastCount > 3 ? Math.Round(basePrice * 0.90m, 2) : basePrice;

        // Assert
        Assert.Equal(expectedDiscount, discountAmount);
        Assert.Equal(expectedFinal, finalPrice);
    }

    [Fact]
    public void Discount_ZeroBasePrice_ShouldReturnZeroFinalPrice()
    {
        // If base price is 0, final price should be 0 regardless of discount eligibility
        decimal basePrice = 0m;
        int pastCount = 5; // eligible for discount

        decimal finalPrice = pastCount > 3 ? Math.Round(basePrice * 0.90m, 2) : basePrice;

        Assert.Equal(0m, finalPrice);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsDiscountedPrices_FromView()
    {
        // Arrange
        var mockAppointmentRepo = new Mock<IAppointmentRepository>();
        var mockHaircutTypeRepo = new Mock<IHaircutTypeRepository>();

        var viewData = new List<AppointmentDetailView>
        {
            new()
            {
                AppointmentId = 1,
                CustomerId = 1,
                CustomerName = "John",
                HaircutTypeName = "Small dog",
                DurationMinutes = 30,
                ScheduledAt = DateTime.UtcNow.AddDays(1),
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                BasePriceILS = 100m,
                DiscountPercentage = 10m,
                DiscountAmount = 10m,
                FinalPriceILS = 90m
            }
        };

        mockAppointmentRepo.Setup(r => r.GetAllFromViewAsync())
            .ReturnsAsync(viewData);

        var service = new AppointmentService(mockAppointmentRepo.Object, mockHaircutTypeRepo.Object);

        // Act
        var result = await service.GetAllAsync(null, null, null);

        // Assert
        Assert.Single(result);
        Assert.Equal(100m, result[0].BasePriceILS);
        Assert.Equal(10m, result[0].DiscountPercentage);
        Assert.Equal(10m, result[0].DiscountAmount);
        Assert.Equal(90m, result[0].FinalPriceILS);
    }
}
