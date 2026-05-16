-- Seed haircut types (only insert if table is empty)
IF NOT EXISTS (SELECT 1 FROM HaircutTypes)
BEGIN
    INSERT INTO HaircutTypes (Name, DurationMinutes, BasePriceILS) VALUES
        ('Small dog', 30, 100.00),
        ('Medium dog', 45, 150.00),
        ('Large dog', 60, 200.00);
END
