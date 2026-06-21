-- ============================================================
-- ГОСТИНИЧНАЯ СИСТЕМА - ПОЛНЫЙ SQL СКРИПТ
-- Версия: 1.0
-- СУБД: Microsoft SQL Server
-- ============================================================

USE master;
GO

-- ============================================================
-- 1. УДАЛЕНИЕ СУЩЕСТВУЮЩЕЙ БАЗЫ (ЕСЛИ ЕСТЬ)
-- ============================================================
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'HotelDB')
BEGIN
    ALTER DATABASE HotelDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE HotelDB;
END
GO

-- ============================================================
-- 2. СОЗДАНИЕ БАЗЫ ДАННЫХ
-- ============================================================
CREATE DATABASE HotelDB;
GO

USE HotelDB;
GO

-- ============================================================
-- 3. СОЗДАНИЕ ТАБЛИЦ
-- ============================================================

-- 3.1. Таблица: Guests (гости)
CREATE TABLE Guests (
    GuestID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Patronymic NVARCHAR(50) NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Phone NVARCHAR(20) NOT NULL,
    PassportSeries NVARCHAR(10) NOT NULL,
    PassportNumber NVARCHAR(20) NOT NULL UNIQUE,
    BirthDate DATE NOT NULL,
    RegistrationAddress NVARCHAR(500) NULL,
    LoyaltyLevel NVARCHAR(20) DEFAULT 'Bronze',
    TotalStays INT DEFAULT 0,
    TotalSpent DECIMAL(12,2) DEFAULT 0,
    IsActive BIT DEFAULT 1,
    IsDeleted BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,
    DeletedAt DATETIME NULL
);
GO

-- 3.2. Таблица: RoomCategories (категории номеров)
CREATE TABLE RoomCategories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL,
    Code NVARCHAR(20) NOT NULL UNIQUE,
    Description NVARCHAR(500) NULL,
    BasePrice DECIMAL(10,2) NOT NULL,
    MaxCapacity INT NOT NULL,
    BedType NVARCHAR(30) NOT NULL,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

-- 3.3. Таблица: Rooms (номера)
CREATE TABLE Rooms (
    RoomID INT IDENTITY(1,1) PRIMARY KEY,
    RoomNumber NVARCHAR(10) NOT NULL UNIQUE,
    CategoryID INT NOT NULL,
    Floor INT NOT NULL,
    Status NVARCHAR(20) DEFAULT 'Available',
    PricePerNight DECIMAL(10,2) NOT NULL,
    Capacity INT NOT NULL,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Rooms_Category FOREIGN KEY (CategoryID) REFERENCES RoomCategories(CategoryID)
);
GO

-- 3.4. Таблица: Bookings (бронирования)
CREATE TABLE Bookings (
    BookingID INT IDENTITY(1,1) PRIMARY KEY,
    BookingNumber NVARCHAR(20) NOT NULL UNIQUE,
    GuestID INT NOT NULL,
    RoomID INT NOT NULL,
    CheckInDate DATE NOT NULL,
    CheckOutDate DATE NOT NULL,
    Status NVARCHAR(20) DEFAULT 'Pending',
    TotalAmount DECIMAL(12,2) NOT NULL,
    PaidAmount DECIMAL(12,2) DEFAULT 0,
    AdultsCount INT DEFAULT 1,
    ChildrenCount INT DEFAULT 0,
    SpecialRequests NVARCHAR(MAX) NULL,
    BookingSource NVARCHAR(50) DEFAULT 'Direct',
    IsActive BIT DEFAULT 1,
    ConfirmedAt DATETIME NULL,
    CancelledAt DATETIME NULL,
    CompletedAt DATETIME NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,
    CONSTRAINT FK_Bookings_Guest FOREIGN KEY (GuestID) REFERENCES Guests(GuestID),
    CONSTRAINT FK_Bookings_Room FOREIGN KEY (RoomID) REFERENCES Rooms(RoomID),
    CONSTRAINT CHK_Bookings_Dates CHECK (CheckInDate < CheckOutDate)
);
GO

-- 3.5. Таблица: StayRecords (записи о проживании)
CREATE TABLE StayRecords (
    StayRecordID INT IDENTITY(1,1) PRIMARY KEY,
    BookingID INT NOT NULL,
    GuestID INT NOT NULL,
    RoomID INT NOT NULL,
    ActualCheckIn DATETIME NOT NULL,
    ActualCheckOut DATETIME NULL,
    CheckInBy INT NULL,
    CheckOutBy INT NULL,
    Status NVARCHAR(20) DEFAULT 'Active',
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,
    CONSTRAINT FK_StayRecords_Booking FOREIGN KEY (BookingID) REFERENCES Bookings(BookingID),
    CONSTRAINT FK_StayRecords_Guest FOREIGN KEY (GuestID) REFERENCES Guests(GuestID),
    CONSTRAINT FK_StayRecords_Room FOREIGN KEY (RoomID) REFERENCES Rooms(RoomID)
);
GO

-- 3.6. Таблица: Services (дополнительные услуги)
CREATE TABLE Services (
    ServiceID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Code NVARCHAR(30) NOT NULL UNIQUE,
    Description NVARCHAR(500) NULL,
    Price DECIMAL(10,2) NOT NULL,
    Category NVARCHAR(50) NOT NULL,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

-- 3.7. Таблица: OrderServices (заказанные услуги)
CREATE TABLE OrderServices (
    OrderServiceID INT IDENTITY(1,1) PRIMARY KEY,
    StayRecordID INT NOT NULL,
    ServiceID INT NOT NULL,
    Quantity INT DEFAULT 1,
    PriceAtTime DECIMAL(10,2) NOT NULL,
    OrderTime DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1,
    CONSTRAINT FK_OrderServices_Stay FOREIGN KEY (StayRecordID) REFERENCES StayRecords(StayRecordID),
    CONSTRAINT FK_OrderServices_Service FOREIGN KEY (ServiceID) REFERENCES Services(ServiceID)
);
GO

-- 3.8. Таблица: Payments (платежи)
CREATE TABLE Payments (
    PaymentID INT IDENTITY(1,1) PRIMARY KEY,
    BookingID INT NOT NULL,
    StayRecordID INT NULL,
    PaymentNumber NVARCHAR(30) NOT NULL UNIQUE,
    Amount DECIMAL(12,2) NOT NULL,
    PaymentMethod NVARCHAR(30) NOT NULL,
    PaymentStatus NVARCHAR(20) DEFAULT 'Pending',
    PaymentDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1,
    CONSTRAINT FK_Payments_Booking FOREIGN KEY (BookingID) REFERENCES Bookings(BookingID),
    CONSTRAINT FK_Payments_Stay FOREIGN KEY (StayRecordID) REFERENCES StayRecords(StayRecordID)
);
GO

-- 3.9. Таблица: Employees (сотрудники)
CREATE TABLE Employees (
    EmployeeID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Position NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Phone NVARCHAR(20) NOT NULL,
    HireDate DATE NOT NULL,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

-- 3.10. Таблица: Users (пользователи системы)
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeID INT NULL,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Role NVARCHAR(30) NOT NULL,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Users_Employee FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID)
);
GO

-- 3.11. Таблица: AuditLog (журнал аудита)
CREATE TABLE AuditLog (
    AuditID INT IDENTITY(1,1) PRIMARY KEY,
    TableName NVARCHAR(50) NOT NULL,
    RecordID INT NOT NULL,
    Action NVARCHAR(20) NOT NULL,
    OldData NVARCHAR(MAX) NULL,
    NewData NVARCHAR(MAX) NULL,
    UserID INT NULL,
    PerformedAt DATETIME DEFAULT GETDATE()
);
GO

-- ============================================================
-- 4. СОЗДАНИЕ ИНДЕКСОВ
-- ============================================================

CREATE INDEX IX_Bookings_Dates ON Bookings(CheckInDate, CheckOutDate);
CREATE INDEX IX_Bookings_Status ON Bookings(Status);
CREATE INDEX IX_Bookings_Guest ON Bookings(GuestID);
CREATE INDEX IX_Bookings_Room ON Bookings(RoomID);

CREATE INDEX IX_Rooms_Status ON Rooms(Status);
CREATE INDEX IX_Rooms_Category ON Rooms(CategoryID);

CREATE INDEX IX_Guests_LastName ON Guests(LastName);
CREATE INDEX IX_Guests_Email ON Guests(Email);

CREATE INDEX IX_StayRecords_Booking ON StayRecords(BookingID);
CREATE INDEX IX_StayRecords_Status ON StayRecords(Status);

CREATE INDEX IX_Payments_Booking ON Payments(BookingID);
CREATE INDEX IX_Payments_Status ON Payments(PaymentStatus);
GO

-- ============================================================
-- 5. СОЗДАНИЕ ПРЕДСТАВЛЕНИЙ (VIEWS)
-- ============================================================

-- 5.1. Свободные номера
CREATE VIEW v_AvailableRooms AS
SELECT r.RoomID, r.RoomNumber, rc.Name AS Category, r.Floor, 
       r.PricePerNight, r.Capacity, rc.MaxCapacity, rc.BedType
FROM Rooms r
JOIN RoomCategories rc ON r.CategoryID = rc.CategoryID
WHERE r.Status = 'Available' AND r.IsActive = 1;
GO

-- 5.2. Текущая загрузка номеров
CREATE VIEW v_RoomOccupancy AS
SELECT r.RoomID, r.RoomNumber, rc.Name AS CategoryName, r.Floor, r.Status AS RoomStatus,
       b.BookingID, b.GuestID, CONCAT(g.LastName, ' ', g.FirstName) AS GuestName,
       b.CheckInDate, b.CheckOutDate, sr.ActualCheckIn, sr.ActualCheckOut,
       CASE 
           WHEN sr.ActualCheckIn IS NOT NULL AND sr.ActualCheckOut IS NULL THEN 'Occupied'
           WHEN b.Status IN ('Confirmed', 'Active') AND b.CheckInDate <= CAST(GETDATE() AS DATE) AND b.CheckOutDate >= CAST(GETDATE() AS DATE) THEN 'Expected'
           ELSE 'Available'
       END AS ActualStatus
FROM Rooms r
LEFT JOIN RoomCategories rc ON r.CategoryID = rc.CategoryID
LEFT JOIN Bookings b ON b.RoomID = r.RoomID AND b.Status IN ('Confirmed', 'Active') 
    AND b.CheckInDate <= CAST(GETDATE() AS DATE) AND b.CheckOutDate >= CAST(GETDATE() AS DATE)
LEFT JOIN StayRecords sr ON sr.BookingID = b.BookingID AND sr.Status = 'Active'
LEFT JOIN Guests g ON b.GuestID = g.GuestID
WHERE r.IsActive = 1;
GO

-- 5.3. Постоянные гости
CREATE VIEW v_LoyalGuests AS
SELECT g.GuestID, CONCAT(g.LastName, ' ', g.FirstName) AS FullName,
       g.Email, g.Phone, g.LoyaltyLevel, g.TotalStays,
       COUNT(DISTINCT b.BookingID) AS BookingCount,
       MAX(b.CheckInDate) AS LastVisit,
       AVG(b.TotalAmount) AS AvgBookingAmount,
       SUM(CASE WHEN b.Status = 'Completed' THEN 1 ELSE 0 END) AS CompletedStays
FROM Guests g
JOIN Bookings b ON b.GuestID = g.GuestID
WHERE g.IsActive = 1
GROUP BY g.GuestID, g.LastName, g.FirstName, g.Email, g.Phone, g.LoyaltyLevel, g.TotalStays
HAVING COUNT(DISTINCT b.BookingID) >= 2;
GO

-- 5.4. Ежедневные доходы
CREATE VIEW v_DailyRevenue AS
SELECT CAST(p.PaymentDate AS DATE) AS RevenueDate,
       COUNT(DISTINCT p.PaymentID) AS PaymentCount,
       SUM(p.Amount) AS TotalAmount,
       AVG(p.Amount) AS AvgAmount,
       COUNT(DISTINCT p.BookingID) AS BookingsPaid
FROM Payments p
WHERE p.PaymentStatus = 'Completed' AND p.IsActive = 1
GROUP BY CAST(p.PaymentDate AS DATE);
GO

-- 5.5. Месячная статистика
CREATE VIEW v_MonthlyStats AS
SELECT YEAR(b.CheckInDate) AS [Year], MONTH(b.CheckInDate) AS [Month],
       COUNT(DISTINCT b.BookingID) AS TotalBookings,
       COUNT(DISTINCT b.RoomID) AS RoomsUsed,
       (SELECT COUNT(*) FROM Rooms WHERE IsActive = 1) AS TotalRooms,
       CAST(COUNT(DISTINCT b.RoomID) * 100.0 / NULLIF((SELECT COUNT(*) FROM Rooms WHERE IsActive = 1), 0) AS DECIMAL(5,2)) AS OccupancyPercent,
       SUM(b.TotalAmount) AS TotalRevenue
FROM Bookings b
WHERE b.Status IN ('Confirmed', 'Active', 'Completed') AND b.IsActive = 1
GROUP BY YEAR(b.CheckInDate), MONTH(b.CheckInDate);
GO

-- 5.6. История гостя
CREATE VIEW v_GuestHistory AS
SELECT g.GuestID, CONCAT(g.LastName, ' ', g.FirstName) AS GuestName,
       b.BookingID, b.BookingNumber, b.CheckInDate, b.CheckOutDate,
       b.Status AS BookingStatus, b.TotalAmount,
       r.RoomNumber, rc.Name AS CategoryName,
       sr.ActualCheckIn, sr.ActualCheckOut, sr.Status AS StayStatus
FROM Guests g
JOIN Bookings b ON b.GuestID = g.GuestID
LEFT JOIN Rooms r ON b.RoomID = r.RoomID
LEFT JOIN RoomCategories rc ON r.CategoryID = rc.CategoryID
LEFT JOIN StayRecords sr ON sr.BookingID = b.BookingID
WHERE g.IsActive = 1;
GO

-- 5.7. Доходы по услугам
CREATE VIEW v_ServiceRevenue AS
SELECT s.ServiceID, s.Name AS ServiceName, s.Category,
       COUNT(DISTINCT os.OrderServiceID) AS OrdersCount,
       SUM(os.Quantity * os.PriceAtTime) AS TotalRevenue,
       AVG(os.PriceAtTime) AS AvgPrice
FROM Services s
JOIN OrderServices os ON os.ServiceID = s.ServiceID
JOIN StayRecords sr ON sr.StayRecordID = os.StayRecordID
WHERE s.IsActive = 1 AND os.IsActive = 1
GROUP BY s.ServiceID, s.Name, s.Category;
GO

-- ============================================================
-- 6. СОЗДАНИЕ ХРАНИМЫХ ПРОЦЕДУР
-- ============================================================

-- 6.1. Проверка доступных номеров
CREATE PROCEDURE sp_GetAvailableRooms
    @CheckInDate DATE,
    @CheckOutDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT r.RoomID, r.RoomNumber, rc.Name AS CategoryName,
           r.Floor, r.PricePerNight, r.Capacity, rc.MaxCapacity, rc.BedType
    FROM Rooms r
    JOIN RoomCategories rc ON r.CategoryID = rc.CategoryID
    WHERE r.Status = 'Available' AND r.IsActive = 1
      AND NOT EXISTS (
          SELECT 1 FROM Bookings b
          WHERE b.RoomID = r.RoomID
            AND b.Status IN ('Confirmed', 'Active', 'Pending')
            AND b.CheckInDate < @CheckOutDate
            AND b.CheckOutDate > @CheckInDate
            AND b.IsActive = 1
      )
    ORDER BY r.PricePerNight;
END;
GO

-- 6.2. Создание бронирования
CREATE PROCEDURE sp_CreateBooking
    @GuestID INT,
    @RoomID INT,
    @CheckInDate DATE,
    @CheckOutDate DATE,
    @AdultsCount INT = 1,
    @ChildrenCount INT = 0,
    @SpecialRequests NVARCHAR(MAX) = NULL,
    @BookingSource NVARCHAR(50) = 'Direct',
    @BookingID INT OUTPUT,
    @TotalAmount DECIMAL(12,2) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        DECLARE @RoomPrice DECIMAL(10,2);
        DECLARE @Nights INT;
        DECLARE @Discount DECIMAL(5,2) = 0;
        DECLARE @GuestLoyalty NVARCHAR(20);
        DECLARE @BookingNumber NVARCHAR(20);
        
        SELECT @RoomPrice = PricePerNight FROM Rooms WHERE RoomID = @RoomID AND IsActive = 1;
        IF @RoomPrice IS NULL BEGIN RAISERROR('Номер не найден', 16, 1); ROLLBACK; RETURN; END;
        
        SET @Nights = DATEDIFF(DAY, @CheckInDate, @CheckOutDate);
        IF @Nights <= 0 BEGIN RAISERROR('Дата выезда должна быть позже даты заезда', 16, 1); ROLLBACK; RETURN; END;
        
        IF EXISTS (SELECT 1 FROM Bookings WHERE RoomID = @RoomID AND Status IN ('Confirmed', 'Active', 'Pending')
                   AND CheckInDate < @CheckOutDate AND CheckOutDate > @CheckInDate AND IsActive = 1)
        BEGIN RAISERROR('Номер занят на выбранные даты', 16, 1); ROLLBACK; RETURN; END;
        
        SELECT @GuestLoyalty = LoyaltyLevel FROM Guests WHERE GuestID = @GuestID;
        SET @Discount = CASE WHEN @GuestLoyalty = 'Platinum' THEN 0.20 WHEN @GuestLoyalty = 'Gold' THEN 0.15 
                             WHEN @GuestLoyalty = 'Silver' THEN 0.10 ELSE 0 END;
        SET @TotalAmount = @RoomPrice * @Nights * (1 - @Discount);
        SET @BookingNumber = 'BKG-' + FORMAT(GETDATE(), 'yyyyMMdd') + '-' + RIGHT('0000' + CAST(ABS(CHECKSUM(NEWID())) % 10000 AS VARCHAR(4)), 4);
        
        INSERT INTO Bookings (BookingNumber, GuestID, RoomID, CheckInDate, CheckOutDate, Status, 
                              TotalAmount, AdultsCount, ChildrenCount, SpecialRequests, BookingSource)
        VALUES (@BookingNumber, @GuestID, @RoomID, @CheckInDate, @CheckOutDate, 'Pending',
                @TotalAmount, @AdultsCount, @ChildrenCount, @SpecialRequests, @BookingSource);
        
        SET @BookingID = SCOPE_IDENTITY();
        UPDATE Rooms SET Status = 'Booked' WHERE RoomID = @RoomID;
        
        COMMIT TRANSACTION;
        SELECT @BookingID AS BookingID, @TotalAmount AS TotalAmount, @BookingNumber AS BookingNumber;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH;
END;
GO

-- 6.3. Заселение гостя
CREATE PROCEDURE sp_CheckIn
    @BookingID INT,
    @EmployeeID INT,
    @StayRecordID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        DECLARE @GuestID INT, @RoomID INT, @BookingStatus NVARCHAR(20), @CheckInDate DATE;
        
        SELECT @GuestID = GuestID, @RoomID = RoomID, @BookingStatus = Status, @CheckInDate = CheckInDate
        FROM Bookings WHERE BookingID = @BookingID AND IsActive = 1;
        
        IF @GuestID IS NULL BEGIN RAISERROR('Бронирование не найдено', 16, 1); ROLLBACK; RETURN; END;
        IF @BookingStatus != 'Confirmed' BEGIN RAISERROR('Бронирование должно быть подтверждено', 16, 1); ROLLBACK; RETURN; END;
        IF CAST(GETDATE() AS DATE) < @CheckInDate BEGIN RAISERROR('Дата заезда еще не наступила', 16, 1); ROLLBACK; RETURN; END;
        
        INSERT INTO StayRecords (BookingID, GuestID, RoomID, ActualCheckIn, CheckInBy, Status)
        VALUES (@BookingID, @GuestID, @RoomID, GETDATE(), @EmployeeID, 'Active');
        SET @StayRecordID = SCOPE_IDENTITY();
        
        UPDATE Bookings SET Status = 'Active', ConfirmedAt = GETDATE() WHERE BookingID = @BookingID;
        UPDATE Rooms SET Status = 'Occupied' WHERE RoomID = @RoomID;
        
        COMMIT TRANSACTION;
        SELECT @StayRecordID AS StayRecordID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH;
END;
GO

-- 6.4. Выселение гостя
CREATE PROCEDURE sp_CheckOut
    @StayRecordID INT,
    @EmployeeID INT,
    @FinalAmount DECIMAL(12,2) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        DECLARE @BookingID INT, @RoomID INT, @GuestID INT;
        DECLARE @TotalServices DECIMAL(12,2) = 0;
        DECLARE @BookingTotal DECIMAL(12,2);
        
        SELECT @BookingID = BookingID, @RoomID = RoomID, @GuestID = GuestID
        FROM StayRecords WHERE StayRecordID = @StayRecordID AND Status = 'Active';
        
        IF @BookingID IS NULL BEGIN RAISERROR('Активная запись проживания не найдена', 16, 1); ROLLBACK; RETURN; END;
        
        SELECT @TotalServices = COALESCE(SUM(Quantity * PriceAtTime), 0)
        FROM OrderServices WHERE StayRecordID = @StayRecordID AND IsActive = 1;
        
        SELECT @BookingTotal = TotalAmount FROM Bookings WHERE BookingID = @BookingID;
        SET @FinalAmount = @BookingTotal + @TotalServices;
        
        UPDATE StayRecords SET ActualCheckOut = GETDATE(), CheckOutBy = @EmployeeID, Status = 'Completed'
        WHERE StayRecordID = @StayRecordID;
        
        UPDATE Bookings SET Status = 'Completed', CompletedAt = GETDATE() WHERE BookingID = @BookingID;
        UPDATE Rooms SET Status = 'Available' WHERE RoomID = @RoomID;
        
        UPDATE Guests SET TotalStays = TotalStays + 1, TotalSpent = TotalSpent + @FinalAmount,
            LoyaltyLevel = CASE WHEN TotalSpent + @FinalAmount >= 50000 THEN 'Platinum'
                                WHEN TotalSpent + @FinalAmount >= 20000 THEN 'Gold'
                                WHEN TotalSpent + @FinalAmount >= 10000 THEN 'Silver'
                                ELSE 'Bronze' END
        WHERE GuestID = @GuestID;
        
        COMMIT TRANSACTION;
        SELECT @FinalAmount AS FinalAmount;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH;
END;
GO

-- 6.5. Отмена бронирования
CREATE PROCEDURE sp_CancelBooking
    @BookingID INT,
    @CancelReason NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        DECLARE @RoomID INT, @CurrentStatus NVARCHAR(20);
        
        SELECT @RoomID = RoomID, @CurrentStatus = Status
        FROM Bookings WHERE BookingID = @BookingID AND IsActive = 1;
        
        IF @RoomID IS NULL BEGIN RAISERROR('Бронирование не найдено', 16, 1); ROLLBACK; RETURN; END;
        IF @CurrentStatus IN ('Completed', 'Cancelled') BEGIN RAISERROR('Бронирование уже завершено или отменено', 16, 1); ROLLBACK; RETURN; END;
        
        UPDATE Bookings SET Status = 'Cancelled', CancelledAt = GETDATE(),
            SpecialRequests = ISNULL(SpecialRequests, '') + CHAR(13) + 'Причина отмены: ' + ISNULL(@CancelReason, 'Не указана')
        WHERE BookingID = @BookingID;
        
        UPDATE Rooms SET Status = 'Available' WHERE RoomID = @RoomID;
        UPDATE Payments SET PaymentStatus = 'Refunded' WHERE BookingID = @BookingID AND PaymentStatus IN ('Pending', 'Completed');
        
        COMMIT TRANSACTION;
        SELECT 'Бронирование отменено' AS Message;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH;
END;
GO

-- ============================================================
-- 7. СОЗДАНИЕ ТРИГГЕРОВ
-- ============================================================

-- 7.1. Триггер проверки доступности номера
CREATE TRIGGER trg_CheckRoomAvailability ON Bookings
INSTEAD OF INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @ConflictingBookings INT, @RoomID INT, @CheckIn DATE, @CheckOut DATE, @BookingID INT;
    
    DECLARE cur CURSOR FOR
    SELECT ISNULL(i.BookingID, 0), i.RoomID, i.CheckInDate, i.CheckOutDate FROM inserted i;
    
    OPEN cur; FETCH NEXT FROM cur INTO @BookingID, @RoomID, @CheckIn, @CheckOut;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SELECT @ConflictingBookings = COUNT(*)
        FROM Bookings WHERE RoomID = @RoomID AND BookingID != @BookingID
          AND Status IN ('Confirmed', 'Active', 'Pending')
          AND CheckInDate < @CheckOut AND CheckOutDate > @CheckIn AND IsActive = 1;
        
        IF @ConflictingBookings > 0
        BEGIN
            RAISERROR('Номер занят на выбранные даты', 16, 1);
            CLOSE cur; DEALLOCATE cur; RETURN;
        END;
        FETCH NEXT FROM cur INTO @BookingID, @RoomID, @CheckIn, @CheckOut;
    END;
    CLOSE cur; DEALLOCATE cur;
    
    IF EXISTS (SELECT * FROM inserted)
    BEGIN
        IF EXISTS (SELECT * FROM deleted)
        BEGIN
            UPDATE Bookings SET GuestID = i.GuestID, RoomID = i.RoomID, CheckInDate = i.CheckInDate,
                CheckOutDate = i.CheckOutDate, Status = i.Status, TotalAmount = i.TotalAmount,
                AdultsCount = i.AdultsCount, ChildrenCount = i.ChildrenCount, UpdatedAt = GETDATE()
            FROM Bookings b INNER JOIN inserted i ON b.BookingID = i.BookingID;
        END
        ELSE
        BEGIN
            INSERT INTO Bookings (BookingNumber, GuestID, RoomID, CheckInDate, CheckOutDate, Status,
                TotalAmount, PaidAmount, AdultsCount, ChildrenCount, SpecialRequests, BookingSource, IsActive)
            SELECT ISNULL(i.BookingNumber, 'BKG-' + FORMAT(GETDATE(), 'yyyyMMdd') + '-' + RIGHT('0000' + CAST(ABS(CHECKSUM(NEWID())) % 10000 AS VARCHAR(4)), 4)),
                   i.GuestID, i.RoomID, i.CheckInDate, i.CheckOutDate, ISNULL(i.Status, 'Pending'),
                   i.TotalAmount, ISNULL(i.PaidAmount, 0), ISNULL(i.AdultsCount, 1), ISNULL(i.ChildrenCount, 0),
                   i.SpecialRequests, ISNULL(i.BookingSource, 'Direct'), ISNULL(i.IsActive, 1)
            FROM inserted i;
        END;
    END;
END;
GO

-- 7.2. Триггер обновления статуса номера при заселении/выселении
CREATE TRIGGER trg_UpdateRoomStatus ON StayRecords
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    IF EXISTS (SELECT * FROM inserted) AND NOT EXISTS (SELECT * FROM deleted)
    BEGIN
        UPDATE Rooms SET Status = 'Occupied' FROM Rooms r INNER JOIN inserted i ON r.RoomID = i.RoomID
        WHERE i.ActualCheckOut IS NULL;
    END;
    
    IF EXISTS (SELECT * FROM inserted i INNER JOIN deleted d ON i.StayRecordID = d.StayRecordID
               WHERE i.ActualCheckOut IS NOT NULL AND d.ActualCheckOut IS NULL)
    BEGIN
        UPDATE Rooms SET Status = 'Available' FROM Rooms r INNER JOIN inserted i ON r.RoomID = i.RoomID
        WHERE i.ActualCheckOut IS NOT NULL;
    END;
END;
GO

-- ============================================================
-- 8. ТЕСТОВЫЕ ДАННЫЕ
-- ============================================================

-- 8.1. Категории номеров
INSERT INTO RoomCategories (Name, Code, Description, BasePrice, MaxCapacity, BedType) VALUES
('Standard', 'STD', 'Standard single room', 3500, 1, 'Single'),
('Standard Plus', 'STD+', 'Standard double room', 4500, 2, 'Double'),
('Comfort', 'CMF', 'Comfortable room', 6000, 2, 'King'),
('Luxury', 'LUX', 'Luxury suite', 10000, 3, 'King'),
('Apartment', 'APT', 'Apartment with kitchen', 12000, 4, 'King+Twin'),
('Economy', 'ECO', 'Economy room', 2500, 1, 'Single');
GO

-- 8.2. Номера
INSERT INTO Rooms (RoomNumber, CategoryID, Floor, Status, PricePerNight, Capacity) VALUES
('101', 1, 1, 'Available', 3500, 1), ('102', 1, 1, 'Available', 3500, 1),
('103', 2, 1, 'Available', 4500, 2), ('104', 2, 1, 'Available', 4500, 2), ('105', 2, 1, 'Available', 4500, 2),
('201', 3, 2, 'Available', 6000, 2), ('202', 3, 2, 'Available', 6000, 2), ('203', 3, 2, 'Available', 6000, 2),
('301', 4, 3, 'Available', 10000, 3), ('302', 4, 3, 'Available', 10000, 3),
('401', 5, 4, 'Available', 12000, 4), ('402', 5, 4, 'Available', 12000, 4),
('501', 6, 5, 'Available', 2500, 1), ('502', 6, 5, 'Available', 2500, 1), ('503', 6, 5, 'Available', 2500, 1);
GO

-- 8.3. Гости
INSERT INTO Guests (FirstName, LastName, Patronymic, Email, Phone, PassportSeries, PassportNumber, BirthDate, RegistrationAddress, LoyaltyLevel) VALUES
('Ivan', 'Petrov', 'Sergeevich', 'ivan.petrov@mail.ru', '+79001111111', '4510', '1234567890', '1990-05-15', 'Moscow, Tverskaya, 1', 'Gold'),
('Maria', 'Ivanova', 'Alexeevna', 'maria.ivanova@gmail.com', '+79002222222', '4511', '2345678901', '1988-08-22', 'Saint Petersburg, Nevsky, 2', 'Silver'),
('Alexey', 'Sidorov', 'Mihailovich', 'alexey.sidorov@yandex.ru', '+79003333333', '4512', '3456789012', '1985-12-10', 'Kazan, Baumana, 3', 'Bronze'),
('Elena', 'Kuznetsova', 'Pavlovna', 'elena.kuznetsova@mail.ru', '+79004444444', '4513', '4567890123', '1995-03-25', 'Novosibirsk, Lenina, 4', 'Platinum'),
('Dmitry', 'Smirnov', 'Igorevich', 'dmitry.smirnov@gmail.com', '+79005555555', '4514', '5678901234', '1982-07-18', 'Ekaterinburg, Malysheva, 5', 'Bronze'),
('Anna', 'Popova', 'Viktorovna', 'anna.popova@yandex.ru', '+79006666666', '4515', '6789012345', '1992-11-30', 'Nizhny Novgorod, Bolshaya Pokrovskaya, 6', 'Silver'),
('Sergey', 'Volkov', 'Andreevich', 'sergey.volkov@gmail.com', '+79007777777', '4516', '7890123456', '1987-09-05', 'Chelyabinsk, Kirova, 7', 'Gold');
GO

-- 8.4. Сотрудники
INSERT INTO Employees (FirstName, LastName, Position, Email, Phone, HireDate) VALUES
('Andrey', 'Morozov', 'Administrator', 'admin@hotel.ru', '+79008888888', '2020-01-15'),
('Olga', 'Novikova', 'Receptionist', 'reception@hotel.ru', '+79008888889', '2021-03-10'),
('Ekaterina', 'Fedorova', 'Receptionist', 'reception2@hotel.ru', '+79008888890', '2022-06-01'),
('Mihail', 'Borisov', 'Manager', 'manager@hotel.ru', '+79008888891', '2021-11-20');
GO

-- 8.5. Услуги
INSERT INTO Services (Name, Code, Description, Price, Category) VALUES
('Breakfast', 'BREAKFAST', 'Breakfast buffet', 1200, 'Food'),
('Dinner', 'DINNER', 'Dinner a la carte', 2500, 'Food'),
('Airport transfer', 'AIRPORT', 'Transfer from airport', 3000, 'Transport'),
('City tour', 'CITY_TOUR', 'Sightseeing tour', 4000, 'Excursion'),
('Spa', 'SPA', 'Spa center visit', 3500, 'Wellness'),
('Laundry', 'LAUNDRY', 'Washing and ironing', 800, 'Other');
GO

-- 8.6. Бронирования (30 шт.)
DECLARE @i INT = 1;
DECLARE @GuestID INT, @RoomID INT, @CheckIn DATE, @CheckOut DATE, @Status NVARCHAR(20), @Total DECIMAL(12,2);

WHILE @i <= 30
BEGIN
    SELECT TOP 1 @GuestID = GuestID FROM Guests ORDER BY NEWID();
    SELECT TOP 1 @RoomID = RoomID FROM Rooms WHERE IsActive = 1 ORDER BY NEWID();
    SET @CheckIn = DATEADD(DAY, -ABS(CHECKSUM(NEWID())) % 90, GETDATE());
    SET @CheckOut = DATEADD(DAY, 1 + ABS(CHECKSUM(NEWID())) % 7, @CheckIn);
    SET @Status = CASE ABS(CHECKSUM(NEWID())) % 6
        WHEN 0 THEN 'Pending' WHEN 1 THEN 'Confirmed' WHEN 2 THEN 'Active'
        WHEN 3 THEN 'Completed' WHEN 4 THEN 'Completed' ELSE 'Cancelled' END;
    SET @Total = 3000 + ABS(CHECKSUM(NEWID())) % 10000;
    
    INSERT INTO Bookings (BookingNumber, GuestID, RoomID, CheckInDate, CheckOutDate, Status, TotalAmount, PaidAmount, AdultsCount, ChildrenCount, BookingSource)
    VALUES ('BKG-' + CAST(@i + 1000 AS VARCHAR(10)), @GuestID, @RoomID, @CheckIn, @CheckOut, @Status, @Total,
            CASE WHEN @Status IN ('Completed', 'Confirmed') THEN @Total * (0.5 + ABS(CHECKSUM(NEWID())) % 50 / 100.0) ELSE 0 END,
            1 + ABS(CHECKSUM(NEWID())) % 3,
            CASE WHEN ABS(CHECKSUM(NEWID())) % 10 > 7 THEN 1 + ABS(CHECKSUM(NEWID())) % 2 ELSE 0 END,
            CASE ABS(CHECKSUM(NEWID())) % 4 WHEN 0 THEN 'Direct' WHEN 1 THEN 'Booking.com' WHEN 2 THEN 'Expedia' ELSE 'TravelLine' END);
    SET @i = @i + 1;
END;
GO

-- 8.7. Записи проживания
INSERT INTO StayRecords (BookingID, GuestID, RoomID, ActualCheckIn, ActualCheckOut, Status)
SELECT TOP 15 b.BookingID, b.GuestID, b.RoomID,
       DATEADD(HOUR, 14 + ABS(CHECKSUM(NEWID())) % 6, CAST(b.CheckInDate AS DATETIME)),
       CASE WHEN b.Status = 'Completed' THEN DATEADD(HOUR, 10 + ABS(CHECKSUM(NEWID())) % 4, CAST(b.CheckOutDate AS DATETIME)) ELSE NULL END,
       CASE WHEN b.Status = 'Completed' THEN 'Completed' ELSE 'Active' END
FROM Bookings b WHERE b.Status IN ('Completed', 'Active', 'Confirmed') ORDER BY NEWID();
GO

-- 8.8. Заказанные услуги
INSERT INTO OrderServices (StayRecordID, ServiceID, Quantity, PriceAtTime, OrderTime)
SELECT TOP 25 sr.StayRecordID, s.ServiceID, 1 + ABS(CHECKSUM(NEWID())) % 3, s.Price,
       DATEADD(HOUR, 8 + ABS(CHECKSUM(NEWID())) % 12, sr.ActualCheckIn)
FROM StayRecords sr CROSS JOIN (SELECT TOP 1 ServiceID, Price FROM Services WHERE IsActive = 1 ORDER BY NEWID()) s
WHERE ABS(CHECKSUM(NEWID())) % 10 > 4;
GO

-- 8.9. Платежи
INSERT INTO Payments (BookingID, PaymentNumber, Amount, PaymentMethod, PaymentStatus, PaymentDate)
SELECT TOP 20 b.BookingID,
       'PAY-' + CAST(ROW_NUMBER() OVER (ORDER BY b.BookingID) + 1000 AS VARCHAR(10)),
       b.TotalAmount * (0.3 + ABS(CHECKSUM(NEWID())) % 70 / 100.0),
       CASE ABS(CHECKSUM(NEWID())) % 3 WHEN 0 THEN 'Cash' WHEN 1 THEN 'Card' ELSE 'Online' END,
       CASE ABS(CHECKSUM(NEWID())) % 5 WHEN 0 THEN 'Pending' WHEN 1 THEN 'Completed' WHEN 2 THEN 'Completed' WHEN 3 THEN 'Completed' ELSE 'Refunded' END,
       DATEADD(HOUR, ABS(CHECKSUM(NEWID())) % 48, b.CreatedAt)
FROM Bookings b WHERE b.Status IN ('Completed', 'Confirmed', 'Active') AND b.PaidAmount > 0;
GO

-- 8.10. Пользователи
INSERT INTO Users (EmployeeID, Username, PasswordHash, Email, Role) VALUES
(1, 'admin', 'hash_admin_123', 'admin@hotel.ru', 'Admin'),
(2, 'reception', 'hash_reception_123', 'reception@hotel.ru', 'Receptionist'),
(3, 'reception2', 'hash_reception2_123', 'reception2@hotel.ru', 'Receptionist'),
(4, 'manager', 'hash_manager_123', 'manager@hotel.ru', 'Manager');
GO

-- ============================================================
-- 9. ПРОВЕРКА ДАННЫХ
-- ============================================================
SELECT 'Guests' AS TableName, COUNT(*) AS [Count] FROM Guests
UNION ALL SELECT 'RoomCategories', COUNT(*) FROM RoomCategories
UNION ALL SELECT 'Rooms', COUNT(*) FROM Rooms
UNION ALL SELECT 'Bookings', COUNT(*) FROM Bookings
UNION ALL SELECT 'StayRecords', COUNT(*) FROM StayRecords
UNION ALL SELECT 'Services', COUNT(*) FROM Services
UNION ALL SELECT 'OrderServices', COUNT(*) FROM OrderServices
UNION ALL SELECT 'Payments', COUNT(*) FROM Payments
UNION ALL SELECT 'Employees', COUNT(*) FROM Employees
UNION ALL SELECT 'Users', COUNT(*) FROM Users
UNION ALL SELECT 'AuditLog', COUNT(*) FROM AuditLog
ORDER BY TableName;
GO

PRINT '========================================';
PRINT 'База данных HotelDB успешно создана!';
PRINT 'Таблицы: 11';
PRINT 'Представления: 7';
PRINT 'Хранимые процедуры: 5';
PRINT 'Триггеры: 2';
PRINT '========================================';
GO