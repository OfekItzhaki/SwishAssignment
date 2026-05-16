CREATE OR ALTER VIEW vw_AppointmentDetails AS
SELECT
    a.Id AS AppointmentId,
    a.CustomerId,
    u.FirstName AS CustomerName,
    ht.Name AS HaircutTypeName,
    ht.DurationMinutes,
    a.ScheduledAt,
    a.CreatedAt,
    ht.BasePriceILS,
    CASE
        WHEN (
            SELECT COUNT(*)
            FROM Appointments past
            WHERE past.CustomerId = a.CustomerId
              AND past.ScheduledAt < GETUTCDATE()
        ) > 3 THEN 10.00
        ELSE 0.00
    END AS DiscountPercentage,
    CASE
        WHEN (
            SELECT COUNT(*)
            FROM Appointments past
            WHERE past.CustomerId = a.CustomerId
              AND past.ScheduledAt < GETUTCDATE()
        ) > 3 THEN ROUND(ht.BasePriceILS * 0.10, 2)
        ELSE 0.00
    END AS DiscountAmount,
    CASE
        WHEN (
            SELECT COUNT(*)
            FROM Appointments past
            WHERE past.CustomerId = a.CustomerId
              AND past.ScheduledAt < GETUTCDATE()
        ) > 3 THEN ROUND(ht.BasePriceILS * 0.90, 2)
        ELSE ht.BasePriceILS
    END AS FinalPriceILS
FROM Appointments a
INNER JOIN Users u ON a.CustomerId = u.Id
INNER JOIN HaircutTypes ht ON a.HaircutTypeId = ht.Id;
