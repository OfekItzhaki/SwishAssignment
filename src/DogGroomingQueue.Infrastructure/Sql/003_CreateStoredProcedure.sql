CREATE OR ALTER PROCEDURE sp_DeleteAppointment
    @AppointmentId INT,
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Check if appointment exists
    IF NOT EXISTS (SELECT 1 FROM Appointments WHERE Id = @AppointmentId)
    BEGIN
        RAISERROR('Appointment not found.', 16, 1);
        RETURN;
    END

    -- Check ownership
    IF NOT EXISTS (SELECT 1 FROM Appointments WHERE Id = @AppointmentId AND CustomerId = @CustomerId)
    BEGIN
        RAISERROR('Forbidden: You do not own this appointment.', 16, 2);
        RETURN;
    END

    DECLARE @ScheduledAt DATETIME2;
    SELECT @ScheduledAt = ScheduledAt FROM Appointments WHERE Id = @AppointmentId;

    -- Check if appointment is in the past
    IF @ScheduledAt < GETUTCDATE()
    BEGIN
        RAISERROR('Past appointments cannot be deleted.', 16, 3);
        RETURN;
    END

    -- Check same-day rule
    IF CAST(@ScheduledAt AS DATE) = CAST(GETUTCDATE() AS DATE)
    BEGIN
        RAISERROR('Same-day appointments cannot be deleted.', 16, 4);
        RETURN;
    END

    -- All checks passed, delete
    DELETE FROM Appointments WHERE Id = @AppointmentId;
END;
