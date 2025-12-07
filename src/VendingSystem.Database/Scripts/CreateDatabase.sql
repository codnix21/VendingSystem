-- Создание базы данных для системы управления вендинговыми аппаратами
-- Нормализация до 3НФ
-- MySQL версия

CREATE DATABASE IF NOT EXISTS VendingSystemDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

USE VendingSystemDB;

-- Таблица стран
CREATE TABLE Countries (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Name VARCHAR(100) NOT NULL UNIQUE,
    Code VARCHAR(3) NOT NULL UNIQUE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Таблица компаний (франчайзи)
CREATE TABLE Companies (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Name VARCHAR(200) NOT NULL,
    Address VARCHAR(500),
    Phone VARCHAR(20),
    Email VARCHAR(100),
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Таблица пользователей
CREATE TABLE Users (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    FullName VARCHAR(200) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    Phone VARCHAR(20),
    PasswordHash VARCHAR(255) NOT NULL,
    Role VARCHAR(50) NOT NULL, -- Administrator, Operator, Engineer, Franchisee
    CompanyId INT NULL,
    PhotoPath VARCHAR(500),
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    IsActive BOOLEAN DEFAULT TRUE,
    FOREIGN KEY (CompanyId) REFERENCES Companies(Id) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Таблица модемов
CREATE TABLE Modems (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    SerialNumber VARCHAR(100) NOT NULL UNIQUE,
    Provider VARCHAR(100),
    PhoneNumber VARCHAR(20),
    IMEI VARCHAR(50),
    Status VARCHAR(50) DEFAULT 'Active',
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Таблица торговых аппаратов
CREATE TABLE VendingMachines (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Name VARCHAR(200) NOT NULL,
    SerialNumber VARCHAR(100) NOT NULL UNIQUE,
    InventoryNumber VARCHAR(100) NOT NULL UNIQUE,
    Model VARCHAR(200) NOT NULL,
    Manufacturer VARCHAR(200) NOT NULL,
    MachineType VARCHAR(50) NOT NULL, -- CardOnly, CashOnly, Both
    Location VARCHAR(500) NOT NULL,
    CountryId INT NOT NULL,
    CompanyId INT NOT NULL,
    ModemId INT NULL,
    
    -- Даты
    ManufactureDate DATE NOT NULL,
    CommissionDate DATE NOT NULL,
    LastVerificationDate DATE NULL,
    VerificationIntervalMonths INT NULL,
    NextServiceDate DATE NULL,
    ServiceDurationHours INT NULL,
    InventoryDate DATE NULL,
    
    -- Характеристики
    ResourceHours INT NOT NULL,
    TotalRevenue DECIMAL(18,2) DEFAULT 0,
    
    -- Статусы
    Status VARCHAR(50) NOT NULL DEFAULT 'Working', -- Working, Broken, InService
    LastVerificationEmployeeId INT NULL,
    
    -- Системные
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedDate DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    
    FOREIGN KEY (CountryId) REFERENCES Countries(Id) ON DELETE RESTRICT,
    FOREIGN KEY (CompanyId) REFERENCES Companies(Id) ON DELETE RESTRICT,
    FOREIGN KEY (ModemId) REFERENCES Modems(Id) ON DELETE SET NULL,
    FOREIGN KEY (LastVerificationEmployeeId) REFERENCES Users(Id) ON DELETE SET NULL,
    
    -- Ограничения (проверки с CURDATE() будут в триггерах)
    CONSTRAINT CK_CommissionDate CHECK (CommissionDate >= ManufactureDate),
    CONSTRAINT CK_ServiceDurationHours CHECK (ServiceDurationHours IS NULL OR (ServiceDurationHours >= 1 AND ServiceDurationHours <= 20)),
    CONSTRAINT CK_ResourceHours CHECK (ResourceHours > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Таблица истории изменения статусов
CREATE TABLE StatusHistory (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    VendingMachineId INT NOT NULL,
    OldStatus VARCHAR(50),
    NewStatus VARCHAR(50) NOT NULL,
    ChangedByUserId INT NULL,
    ChangeDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    Reason VARCHAR(500),
    FOREIGN KEY (VendingMachineId) REFERENCES VendingMachines(Id) ON DELETE CASCADE,
    FOREIGN KEY (ChangedByUserId) REFERENCES Users(Id) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Таблица товаров
CREATE TABLE Products (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Name VARCHAR(200) NOT NULL,
    Description TEXT,
    Price DECIMAL(18,2) NOT NULL,
    MinStockLevel INT NOT NULL DEFAULT 0,
    AverageDailySales DECIMAL(10,2) DEFAULT 0,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT CK_Price CHECK (Price >= 0),
    CONSTRAINT CK_MinStockLevel CHECK (MinStockLevel >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Таблица наличия товаров в аппаратах
CREATE TABLE MachineProducts (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    VendingMachineId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL DEFAULT 0,
    SlotNumber INT,
    LastRestockedDate DATETIME,
    FOREIGN KEY (VendingMachineId) REFERENCES VendingMachines(Id) ON DELETE CASCADE,
    FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE CASCADE,
    UNIQUE KEY UK_MachineProduct (VendingMachineId, ProductId),
    CONSTRAINT CK_Quantity CHECK (Quantity >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Таблица продаж
CREATE TABLE Sales (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    VendingMachineId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL,
    PaymentMethod VARCHAR(50) NOT NULL, -- Cash, Card, QR
    SaleDateTime DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (VendingMachineId) REFERENCES VendingMachines(Id) ON DELETE RESTRICT,
    FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE RESTRICT,
    CONSTRAINT CK_Quantity_Sales CHECK (Quantity > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Таблица обслуживания
CREATE TABLE Maintenance (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    VendingMachineId INT NOT NULL,
    MaintenanceDate DATETIME NOT NULL,
    MaintenanceType VARCHAR(50) NOT NULL, -- Planned, Emergency, Repair
    Description TEXT,
    Problems TEXT,
    PerformedByUserId INT NOT NULL,
    DurationHours DECIMAL(5,2),
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (VendingMachineId) REFERENCES VendingMachines(Id) ON DELETE RESTRICT,
    FOREIGN KEY (PerformedByUserId) REFERENCES Users(Id) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Таблица заявок на обслуживание
CREATE TABLE ServiceRequests (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    VendingMachineId INT NOT NULL,
    RequestType VARCHAR(50) NOT NULL, -- Planned, Emergency, Accident
    Priority INT DEFAULT 0, -- 0 - Normal, 1 - High, 2 - Critical
    Status VARCHAR(50) NOT NULL DEFAULT 'New', -- New, Assigned, InProgress, Completed, Cancelled
    AssignedToUserId INT NULL,
    ScheduledDate DATE,
    ScheduledTime TIME,
    Description TEXT,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedDate DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (VendingMachineId) REFERENCES VendingMachines(Id) ON DELETE RESTRICT,
    FOREIGN KEY (AssignedToUserId) REFERENCES Users(Id) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Таблица истории изменения статусов заявок
CREATE TABLE ServiceRequestStatusHistory (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    ServiceRequestId INT NOT NULL,
    OldStatus VARCHAR(50),
    NewStatus VARCHAR(50) NOT NULL,
    ChangedByUserId INT NULL,
    ChangeDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    Reason VARCHAR(500),
    FOREIGN KEY (ServiceRequestId) REFERENCES ServiceRequests(Id) ON DELETE CASCADE,
    FOREIGN KEY (ChangedByUserId) REFERENCES Users(Id) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Таблица протоколов осмотра
CREATE TABLE InspectionProtocols (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    ServiceRequestId INT NOT NULL,
    VendingMachineId INT NOT NULL,
    InspectionDate DATETIME NOT NULL,
    PerformedByUserId INT NOT NULL,
    InspectionType VARCHAR(50) NOT NULL, -- Planned, Emergency
    
    -- Данные осмотра (JSON для гибкости)
    InspectionData LONGTEXT, -- JSON с чек-листом
    PhotosPaths LONGTEXT, -- JSON массив путей к фото
    VideoPath VARCHAR(500),
    Notes TEXT,
    
    -- Параметры
    Pressure DECIMAL(10,2),
    Temperature DECIMAL(10,2),
    CounterReading INT,
    
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (ServiceRequestId) REFERENCES ServiceRequests(Id) ON DELETE RESTRICT,
    FOREIGN KEY (VendingMachineId) REFERENCES VendingMachines(Id) ON DELETE RESTRICT,
    FOREIGN KEY (PerformedByUserId) REFERENCES Users(Id) ON DELETE RESTRICT,
    CONSTRAINT CK_CounterReading CHECK (CounterReading IS NULL OR (CounterReading >= 0 AND CounterReading <= 65000))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Таблица компетенций сотрудников (какие модели могут обслуживать)
CREATE TABLE EmployeeCompetencies (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    UserId INT NOT NULL,
    MachineModel VARCHAR(200) NOT NULL,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    UNIQUE KEY UK_EmployeeCompetency (UserId, MachineModel)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Таблица событий/уведомлений
CREATE TABLE Notifications (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    VendingMachineId INT NULL,
    UserId INT NULL,
    Type VARCHAR(50) NOT NULL, -- Critical, Warning, Info
    Title VARCHAR(200) NOT NULL,
    Message TEXT NOT NULL,
    IsRead BOOLEAN DEFAULT FALSE,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (VendingMachineId) REFERENCES VendingMachines(Id) ON DELETE CASCADE,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Таблица новостей
CREATE TABLE News (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Title VARCHAR(200) NOT NULL,
    Content LONGTEXT NOT NULL,
    AuthorId INT NOT NULL,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    IsPublished BOOLEAN DEFAULT TRUE,
    FOREIGN KEY (AuthorId) REFERENCES Users(Id) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Индексы для оптимизации
CREATE INDEX IX_VendingMachines_CompanyId ON VendingMachines(CompanyId);
CREATE INDEX IX_VendingMachines_Status ON VendingMachines(Status);
CREATE INDEX IX_Sales_VendingMachineId ON Sales(VendingMachineId);
CREATE INDEX IX_Sales_SaleDateTime ON Sales(SaleDateTime);
CREATE INDEX IX_ServiceRequests_Status ON ServiceRequests(Status);
CREATE INDEX IX_ServiceRequests_AssignedToUserId ON ServiceRequests(AssignedToUserId);
CREATE INDEX IX_ServiceRequests_ScheduledDate ON ServiceRequests(ScheduledDate);

-- Триггеры для проверки дат и логирования изменений
DELIMITER $$

-- Триггер для проверки дат при вставке
CREATE TRIGGER TR_VendingMachines_ValidateDates_Insert
BEFORE INSERT ON VendingMachines
FOR EACH ROW
BEGIN
    -- Проверка даты ввода в эксплуатацию
    IF NEW.CommissionDate > CURDATE() THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Дата ввода в эксплуатацию не может быть позже текущей даты';
    END IF;
    
    -- Проверка даты последней поверки
    IF NEW.LastVerificationDate IS NOT NULL THEN
        IF NEW.LastVerificationDate < NEW.ManufactureDate THEN
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Дата последней поверки не может быть раньше даты изготовления';
        END IF;
        IF NEW.LastVerificationDate > CURDATE() THEN
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Дата последней поверки не может быть позже текущей даты';
        END IF;
    END IF;
    
    -- Проверка даты инвентаризации
    IF NEW.InventoryDate IS NOT NULL THEN
        IF NEW.InventoryDate < NEW.ManufactureDate THEN
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Дата инвентаризации не может быть раньше даты изготовления';
        END IF;
        IF NEW.InventoryDate > CURDATE() THEN
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Дата инвентаризации не может быть позже текущей даты';
        END IF;
    END IF;
    
    -- Проверка даты следующего обслуживания
    IF NEW.NextServiceDate IS NOT NULL AND NEW.NextServiceDate <= CURDATE() THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Дата следующего обслуживания должна быть позже текущей даты';
    END IF;
END$$

-- Триггер для проверки дат при обновлении
CREATE TRIGGER TR_VendingMachines_ValidateDates_Update
BEFORE UPDATE ON VendingMachines
FOR EACH ROW
BEGIN
    -- Проверка даты ввода в эксплуатацию
    IF NEW.CommissionDate > CURDATE() THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Дата ввода в эксплуатацию не может быть позже текущей даты';
    END IF;
    
    -- Проверка даты последней поверки
    IF NEW.LastVerificationDate IS NOT NULL THEN
        IF NEW.LastVerificationDate < NEW.ManufactureDate THEN
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Дата последней поверки не может быть раньше даты изготовления';
        END IF;
        IF NEW.LastVerificationDate > CURDATE() THEN
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Дата последней поверки не может быть позже текущей даты';
        END IF;
    END IF;
    
    -- Проверка даты инвентаризации
    IF NEW.InventoryDate IS NOT NULL THEN
        IF NEW.InventoryDate < NEW.ManufactureDate THEN
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Дата инвентаризации не может быть раньше даты изготовления';
        END IF;
        IF NEW.InventoryDate > CURDATE() THEN
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Дата инвентаризации не может быть позже текущей даты';
        END IF;
    END IF;
    
    -- Проверка даты следующего обслуживания
    IF NEW.NextServiceDate IS NOT NULL AND NEW.NextServiceDate <= CURDATE() THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Дата следующего обслуживания должна быть позже текущей даты';
    END IF;
END$$

-- Триггер для логирования изменения статусов
CREATE TRIGGER TR_VendingMachines_StatusHistory
AFTER UPDATE ON VendingMachines
FOR EACH ROW
BEGIN
    IF OLD.Status != NEW.Status THEN
        INSERT INTO StatusHistory (VendingMachineId, OldStatus, NewStatus, ChangeDate)
        VALUES (NEW.Id, OLD.Status, NEW.Status, NOW());
    END IF;
END$$

CREATE TRIGGER TR_ServiceRequests_StatusHistory
AFTER UPDATE ON ServiceRequests
FOR EACH ROW
BEGIN
    IF OLD.Status != NEW.Status THEN
        INSERT INTO ServiceRequestStatusHistory (ServiceRequestId, OldStatus, NewStatus, ChangeDate)
        VALUES (NEW.Id, OLD.Status, NEW.Status, NOW());
    END IF;
END$$

DELIMITER ;

-- Функция для расчета следующей даты поверки
DELIMITER $$

CREATE FUNCTION GetNextVerificationDate(
    LastVerificationDate DATE,
    VerificationIntervalMonths INT
)
RETURNS DATE
DETERMINISTIC
READS SQL DATA
BEGIN
    IF LastVerificationDate IS NULL OR VerificationIntervalMonths IS NULL THEN
        RETURN NULL;
    END IF;
    
    RETURN DATE_ADD(LastVerificationDate, INTERVAL VerificationIntervalMonths MONTH);
END$$

DELIMITER ;

-- Представление для мониторинга ТА
CREATE VIEW VW_VendingMachineMonitoring AS
SELECT 
    vm.Id,
    vm.Name,
    vm.SerialNumber,
    vm.Model,
    vm.Status,
    vm.Location,
    c.Name AS CompanyName,
    m.SerialNumber AS ModemSerialNumber,
    m.Provider AS ModemProvider,
    vm.TotalRevenue,
    vm.NextServiceDate,
    vm.LastVerificationDate,
    GetNextVerificationDate(vm.LastVerificationDate, vm.VerificationIntervalMonths) AS NextVerificationDate,
    (SELECT COUNT(*) FROM Sales s WHERE s.VendingMachineId = vm.Id) AS TotalSales,
    (SELECT COALESCE(SUM(TotalAmount), 0) FROM Sales s WHERE s.VendingMachineId = vm.Id AND s.SaleDateTime >= DATE_SUB(NOW(), INTERVAL 30 DAY)) AS RevenueLast30Days
FROM VendingMachines vm
LEFT JOIN Companies c ON vm.CompanyId = c.Id
LEFT JOIN Modems m ON vm.ModemId = m.Id;
