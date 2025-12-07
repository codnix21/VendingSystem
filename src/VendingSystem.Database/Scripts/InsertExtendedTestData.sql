-- Расширенные тестовые данные для веб-модуля
-- MySQL версия
-- Выполнять ПОСЛЕ InsertTestData.sql

USE VendingSystemDB;

-- Добавляем больше инженеров
INSERT INTO Users (FullName, Email, Phone, PasswordHash, Role, CompanyId, IsActive) VALUES
('Кузнецов Алексей Викторович', 'kuznetsov@vending.ru', '+7 (495) 555-55-55', 'test:Password123!', 'Engineer', 1, TRUE),
('Морозов Дмитрий Сергеевич', 'morozov@vending.ru', '+7 (495) 666-66-66', 'test:Password123!', 'Engineer', 1, TRUE),
('Волков Игорь Петрович', 'volkov@vending.ru', '+7 (495) 777-77-77', 'test:Password123!', 'Engineer', 2, TRUE);

-- Добавляем больше торговых автоматов
INSERT INTO VendingMachines (
    Name, SerialNumber, InventoryNumber, Model, Manufacturer, MachineType,
    Location, CountryId, CompanyId, ModemId,
    ManufactureDate, CommissionDate, LastVerificationDate, VerificationIntervalMonths,
    NextServiceDate, ServiceDurationHours, InventoryDate,
    ResourceHours, Status, LastVerificationEmployeeId
) VALUES
('ТА-005 БЦ "Столица"', 'SN-005', 'INV-005', 'VM-2000', 'VendingTech', 'Both',
 'г. Москва, БЦ "Столица", 2 этаж', 1, 1, 1,
 DATE_SUB(CURDATE(), INTERVAL 1 YEAR), DATE_SUB(CURDATE(), INTERVAL 10 MONTH), DATE_SUB(CURDATE(), INTERVAL 6 MONTH), 12,
 DATE_ADD(CURDATE(), INTERVAL 15 DAY), 2, DATE_SUB(CURDATE(), INTERVAL 10 MONTH),
 9000, 'Working', 3),

('ТА-006 Вокзал', 'SN-006', 'INV-006', 'VM-1500', 'VendingTech', 'CardOnly',
 'г. Москва, Казанский вокзал, зал ожидания', 1, 1, 2,
 DATE_SUB(CURDATE(), INTERVAL 8 MONTH), DATE_SUB(CURDATE(), INTERVAL 7 MONTH), DATE_SUB(CURDATE(), INTERVAL 3 MONTH), 12,
 DATE_ADD(CURDATE(), INTERVAL 25 DAY), 3, DATE_SUB(CURDATE(), INTERVAL 7 MONTH),
 7500, 'Working', 3),

('ТА-007 Университет', 'SN-007', 'INV-007', 'VM-3000', 'CoffeeMaster', 'Both',
 'г. Москва, МГУ, корпус А, 1 этаж', 1, 2, 3,
 DATE_SUB(CURDATE(), INTERVAL 6 MONTH), DATE_SUB(CURDATE(), INTERVAL 5 MONTH), NULL, 12,
 DATE_ADD(CURDATE(), INTERVAL 5 DAY), 4, DATE_SUB(CURDATE(), INTERVAL 5 MONTH),
 11000, 'InService', NULL),

('ТА-008 Больница', 'SN-008', 'INV-008', 'VM-2000', 'VendingTech', 'Both',
 'г. Москва, больница №1, холл', 1, 1, 4,
 DATE_SUB(CURDATE(), INTERVAL 4 MONTH), DATE_SUB(CURDATE(), INTERVAL 3 MONTH), DATE_SUB(CURDATE(), INTERVAL 1 MONTH), 12,
 DATE_ADD(CURDATE(), INTERVAL 12 DAY), 2, DATE_SUB(CURDATE(), INTERVAL 3 MONTH),
 8500, 'Working', 4);

-- Сохраняем ID новых торговых автоматов в переменные
SET @vm5_id = (SELECT Id FROM VendingMachines WHERE SerialNumber = 'SN-005' LIMIT 1);
SET @vm6_id = (SELECT Id FROM VendingMachines WHERE SerialNumber = 'SN-006' LIMIT 1);
SET @vm7_id = (SELECT Id FROM VendingMachines WHERE SerialNumber = 'SN-007' LIMIT 1);
SET @vm8_id = (SELECT Id FROM VendingMachines WHERE SerialNumber = 'SN-008' LIMIT 1);

-- Добавляем больше записей обслуживания (прошлые, текущие, будущие)
INSERT INTO Maintenance (VendingMachineId, MaintenanceDate, MaintenanceType, Description, PerformedByUserId, DurationHours, Problems) VALUES
-- Прошлые обслуживания (для автоматов 1-4 из InsertTestData.sql)
(1, DATE_SUB(NOW(), INTERVAL 3 MONTH), 'Planned', 'Плановое ТО: полная проверка, чистка, пополнение', 3, 2.5, NULL),
(2, DATE_SUB(NOW(), INTERVAL 2 MONTH), 'Planned', 'Плановое ТО: замена фильтров, пополнение товаров', 4, 3.0, NULL),
(3, DATE_SUB(NOW(), INTERVAL 1 MONTH), 'Planned', 'Плановое ТО: проверка работы всех систем', 3, 2.0, NULL),
(4, DATE_SUB(NOW(), INTERVAL 3 WEEK), 'Emergency', 'Аварийное обслуживание: замена сломанного экрана', 4, 5.0, 'Сломан экран дисплея'),
-- Прошлые обслуживания (для новых автоматов 5-8)
(@vm5_id, DATE_SUB(NOW(), INTERVAL 2 WEEK), 'Planned', 'Плановое ТО: чистка, пополнение', 5, 2.0, NULL),
(@vm6_id, DATE_SUB(NOW(), INTERVAL 1 WEEK), 'Planned', 'Плановое ТО: проверка работы', 6, 2.5, NULL),

-- Текущие/приближающиеся обслуживания (декабрь 2025)
(1, DATE_ADD(CURDATE(), INTERVAL 2 DAY), 'Planned', 'Плановое ТО: чистка, проверка, пополнение', 3, 2.0, NULL),
(2, DATE_ADD(CURDATE(), INTERVAL 5 DAY), 'Planned', 'Плановое ТО: замена фильтров', 4, 3.0, NULL),
(3, DATE_ADD(CURDATE(), INTERVAL 7 DAY), 'Planned', 'Плановое ТО: полная проверка', 5, 2.5, NULL),
(@vm5_id, DATE_ADD(CURDATE(), INTERVAL 10 DAY), 'Planned', 'Плановое ТО: чистка, пополнение', 6, 2.0, NULL),
(@vm6_id, DATE_ADD(CURDATE(), INTERVAL 12 DAY), 'Planned', 'Плановое ТО: проверка работы', 3, 2.5, NULL),
(@vm7_id, DATE_ADD(CURDATE(), INTERVAL 3 DAY), 'Emergency', 'Срочное обслуживание: не работает прием денег', 4, 4.0, 'Не работает купюроприемник'),
(@vm8_id, DATE_ADD(CURDATE(), INTERVAL 8 DAY), 'Planned', 'Плановое ТО: чистка, пополнение', 5, 2.0, NULL),

-- Дополнительные записи на декабрь 2025 для заполнения календаря
(1, DATE_ADD(CURDATE(), INTERVAL 15 DAY), 'Planned', 'Плановое ТО: полная проверка систем', 3, 2.5, NULL),
(2, DATE_ADD(CURDATE(), INTERVAL 18 DAY), 'Planned', 'Плановое ТО: замена расходных материалов', 4, 3.0, NULL),
(3, DATE_ADD(CURDATE(), INTERVAL 20 DAY), 'Planned', 'Плановое ТО: чистка и дезинфекция', 5, 2.0, NULL),
(4, DATE_ADD(CURDATE(), INTERVAL 22 DAY), 'Planned', 'Плановое ТО: проверка работы всех систем', 6, 2.5, NULL),
(@vm5_id, DATE_ADD(CURDATE(), INTERVAL 25 DAY), 'Planned', 'Плановое ТО: пополнение товаров', 3, 2.0, NULL),

-- Будущие обслуживания
(1, DATE_ADD(CURDATE(), INTERVAL 1 MONTH), 'Planned', 'Плановое ТО: полная проверка', 3, 2.5, NULL),
(2, DATE_ADD(CURDATE(), INTERVAL 1 MONTH), 'Planned', 'Плановое ТО: замена фильтров', 4, 3.0, NULL),
(3, DATE_ADD(CURDATE(), INTERVAL 1 MONTH), 'Planned', 'Плановое ТО: проверка работы', 5, 2.0, NULL),
(4, DATE_ADD(CURDATE(), INTERVAL 1 MONTH), 'Planned', 'Плановое ТО: чистка, пополнение', 6, 2.5, NULL),
(@vm5_id, DATE_ADD(CURDATE(), INTERVAL 1 MONTH), 'Planned', 'Плановое ТО: полная проверка', 3, 2.5, NULL),
(@vm6_id, DATE_ADD(CURDATE(), INTERVAL 1 MONTH), 'Planned', 'Плановое ТО: замена фильтров', 4, 3.0, NULL);

-- Добавляем больше заявок на обслуживание с разными статусами
INSERT INTO ServiceRequests (VendingMachineId, RequestType, Priority, Status, AssignedToUserId, ScheduledDate, ScheduledTime, Description, CreatedDate) VALUES
-- Новые заявки (без назначенного инженера)
(3, 'Planned', 0, 'New', NULL, DATE_ADD(CURDATE(), INTERVAL 14 DAY), '10:00:00', 'Плановое техническое обслуживание', NOW()),
(@vm5_id, 'Planned', 0, 'New', NULL, DATE_ADD(CURDATE(), INTERVAL 16 DAY), '11:00:00', 'Плановое техническое обслуживание', NOW()),
(@vm6_id, 'Planned', 0, 'New', NULL, DATE_ADD(CURDATE(), INTERVAL 18 DAY), '14:00:00', 'Плановое техническое обслуживание', NOW()),

-- Назначенные заявки
(3, 'Planned', 0, 'Assigned', 5, DATE_ADD(CURDATE(), INTERVAL 2 DAY), '09:00:00', 'Плановое техническое обслуживание', DATE_SUB(NOW(), INTERVAL 2 DAY)),
(@vm5_id, 'Planned', 0, 'Assigned', 6, DATE_ADD(CURDATE(), INTERVAL 4 DAY), '13:00:00', 'Плановое техническое обслуживание', DATE_SUB(NOW(), INTERVAL 1 DAY)),
(@vm7_id, 'Emergency', 2, 'Assigned', 4, DATE_ADD(CURDATE(), INTERVAL 1 DAY), '08:00:00', 'Срочный ремонт - не работает прием денег', NOW()),
(@vm8_id, 'Planned', 0, 'Assigned', 3, DATE_ADD(CURDATE(), INTERVAL 6 DAY), '15:00:00', 'Плановое техническое обслуживание', DATE_SUB(NOW(), INTERVAL 3 DAY)),

-- Выполненные заявки
(1, 'Planned', 0, 'Completed', 3, DATE_SUB(CURDATE(), INTERVAL 1 DAY), '10:00:00', 'Плановое техническое обслуживание - выполнено', DATE_SUB(NOW(), INTERVAL 5 DAY)),
(2, 'Planned', 0, 'Completed', 4, DATE_SUB(CURDATE(), INTERVAL 3 DAY), '14:00:00', 'Плановое техническое обслуживание - выполнено', DATE_SUB(NOW(), INTERVAL 7 DAY)),
(4, 'Emergency', 2, 'Completed', 4, DATE_SUB(CURDATE(), INTERVAL 2 DAY), '09:00:00', 'Аварийный ремонт - выполнено', DATE_SUB(NOW(), INTERVAL 4 DAY)),

-- Просроченные заявки
(1, 'Planned', 1, 'Assigned', 3, DATE_SUB(CURDATE(), INTERVAL 5 DAY), '10:00:00', 'Плановое техническое обслуживание - просрочено', DATE_SUB(NOW(), INTERVAL 10 DAY)),
(2, 'Planned', 1, 'Assigned', 4, DATE_SUB(CURDATE(), INTERVAL 3 DAY), '14:00:00', 'Плановое техническое обслуживание - просрочено', DATE_SUB(NOW(), INTERVAL 8 DAY)),
(3, 'Emergency', 2, 'Assigned', 5, DATE_SUB(CURDATE(), INTERVAL 1 DAY), '09:00:00', 'Срочный ремонт - просрочено', DATE_SUB(NOW(), INTERVAL 6 DAY));

-- Добавляем компетенции для новых инженеров
INSERT INTO EmployeeCompetencies (UserId, MachineModel) VALUES
(5, 'VM-2000'),
(5, 'VM-1500'),
(6, 'VM-2000'),
(6, 'VM-3000'),
(7, 'VM-1500'),
(7, 'VM-3000');

-- Добавляем больше продаж для статистики
INSERT INTO Sales (VendingMachineId, ProductId, Quantity, UnitPrice, TotalAmount, PaymentMethod, SaleDateTime) VALUES
-- Продажи за последние дни (для автоматов 1-4)
(1, 1, 1, 80.00, 80.00, 'Card', DATE_SUB(NOW(), INTERVAL 6 DAY)),
(1, 2, 1, 120.00, 120.00, 'Cash', DATE_SUB(NOW(), INTERVAL 5 DAY)),
(2, 1, 2, 80.00, 160.00, 'Card', DATE_SUB(NOW(), INTERVAL 4 DAY)),
(2, 2, 1, 120.00, 120.00, 'QR', DATE_SUB(NOW(), INTERVAL 3 DAY)),
(3, 1, 1, 80.00, 80.00, 'Card', DATE_SUB(NOW(), INTERVAL 2 DAY)),
(3, 2, 1, 120.00, 120.00, 'Cash', DATE_SUB(NOW(), INTERVAL 1 DAY)),
(4, 1, 1, 80.00, 80.00, 'Card', NOW()),
-- Продажи для новых автоматов 5-8
(@vm5_id, 1, 2, 80.00, 160.00, 'Card', DATE_SUB(NOW(), INTERVAL 1 DAY)),
(@vm5_id, 2, 1, 120.00, 120.00, 'QR', NOW()),
(@vm6_id, 1, 1, 80.00, 80.00, 'Card', DATE_SUB(NOW(), INTERVAL 2 DAY)),
(@vm6_id, 3, 1, 130.00, 130.00, 'Card', DATE_SUB(NOW(), INTERVAL 1 DAY)),
(@vm7_id, 1, 1, 80.00, 80.00, 'Card', NOW()),
(@vm8_id, 1, 1, 80.00, 80.00, 'Card', DATE_SUB(NOW(), INTERVAL 1 DAY)),
(@vm8_id, 2, 1, 120.00, 120.00, 'Cash', NOW());

-- Обновляем общую выручку аппаратов
UPDATE VendingMachines vm
SET TotalRevenue = (
    SELECT COALESCE(SUM(TotalAmount), 0)
    FROM Sales s
    WHERE s.VendingMachineId = vm.Id
);

