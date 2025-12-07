-- Вставка тестовых данных
-- MySQL версия

USE VendingSystemDB;

-- Страны
INSERT INTO Countries (Name, Code) VALUES
('Россия', 'RUS'),
('Китай', 'CHN'),
('Германия', 'DEU'),
('Япония', 'JPN'),
('США', 'USA');

-- Компании
INSERT INTO Companies (Name, Address, Phone, Email) VALUES
('ООО "Вендинг Плюс"', 'г. Москва, ул. Ленина, д. 1', '+7 (495) 123-45-67', 'info@vendingplus.ru'),
('ИП Иванов И.И.', 'г. Санкт-Петербург, пр. Невский, д. 50', '+7 (812) 234-56-78', 'ivanov@mail.ru'),
('ООО "Автоматы Сибири"', 'г. Новосибирск, ул. Красный проспект, д. 20', '+7 (383) 345-67-89', 'info@automaty-sib.ru');

-- Пользователи (пароли: Password123!)
-- Используем простой формат "test:Password123!" для тестирования
-- В продакшене должны использоваться BCrypt хеши
INSERT INTO Users (FullName, Email, Phone, PasswordHash, Role, CompanyId) VALUES
('Администратор Системы', 'admin@vending.ru', '+7 (495) 111-11-11', 'test:Password123!', 'Administrator', NULL),
('Иванов Иван Иванович', 'ivanov@vending.ru', '+7 (495) 222-22-22', 'test:Password123!', 'Franchisee', 1),
('Петров Петр Петрович', 'petrov@vending.ru', '+7 (495) 333-33-33', 'test:Password123!', 'Engineer', 1),
('Сидоров Сидор Сидорович', 'sidorov@vending.ru', '+7 (495) 444-44-44', 'test:Password123!', 'Engineer', 1);

-- Модемы
INSERT INTO Modems (SerialNumber, Provider, PhoneNumber, IMEI, Status) VALUES
('MOD-001', 'МТС', '+7 (999) 111-11-11', 'IMEI001', 'Active'),
('MOD-002', 'Билайн', '+7 (999) 222-22-22', 'IMEI002', 'Active'),
('MOD-003', 'Мегафон', '+7 (999) 333-33-33', 'IMEI003', 'Active'),
('MOD-004', 'Теле2', '+7 (999) 444-44-44', 'IMEI004', 'Active');

-- Торговые аппараты
-- Используем динамические даты для NextServiceDate, чтобы они всегда были в будущем
-- Используем вложенные DATE_SUB для комбинированных интервалов
INSERT INTO VendingMachines (
    Name, SerialNumber, InventoryNumber, Model, Manufacturer, MachineType,
    Location, CountryId, CompanyId, ModemId,
    ManufactureDate, CommissionDate, LastVerificationDate, VerificationIntervalMonths,
    NextServiceDate, ServiceDurationHours, InventoryDate,
    ResourceHours, Status, LastVerificationEmployeeId
) VALUES
('ТА-001 ТЦ "Мега"', 'SN-001', 'INV-001', 'VM-2000', 'VendingTech', 'Both',
 'г. Москва, ТЦ "Мега", 1 этаж', 1, 1, 1,
 DATE_SUB(CURDATE(), INTERVAL 2 YEAR), DATE_SUB(DATE_SUB(CURDATE(), INTERVAL 1 YEAR), INTERVAL 11 MONTH), DATE_SUB(CURDATE(), INTERVAL 1 YEAR), 12,
 DATE_ADD(CURDATE(), INTERVAL 30 DAY), 2, DATE_SUB(DATE_SUB(CURDATE(), INTERVAL 1 YEAR), INTERVAL 11 MONTH),
 10000, 'Working', 2),

('ТА-002 Офис "Сбер"', 'SN-002', 'INV-002', 'VM-1500', 'VendingTech', 'CardOnly',
 'г. Москва, офис Сбербанка, 3 этаж', 1, 1, 2,
 DATE_SUB(DATE_SUB(CURDATE(), INTERVAL 1 YEAR), INTERVAL 9 MONTH), DATE_SUB(DATE_SUB(CURDATE(), INTERVAL 1 YEAR), INTERVAL 8 MONTH), DATE_SUB(CURDATE(), INTERVAL 9 MONTH), 12,
 DATE_ADD(CURDATE(), INTERVAL 45 DAY), 3, DATE_SUB(DATE_SUB(CURDATE(), INTERVAL 1 YEAR), INTERVAL 8 MONTH),
 8000, 'Working', 2),

('ТА-003 Метро "Красные ворота"', 'SN-003', 'INV-003', 'VM-3000', 'CoffeeMaster', 'Both',
 'г. Москва, станция метро "Красные ворота"', 1, 2, 3,
 DATE_SUB(DATE_SUB(CURDATE(), INTERVAL 1 YEAR), INTERVAL 7 MONTH), DATE_SUB(DATE_SUB(CURDATE(), INTERVAL 1 YEAR), INTERVAL 6 MONTH), DATE_SUB(CURDATE(), INTERVAL 7 MONTH), 12,
 DATE_ADD(CURDATE(), INTERVAL 60 DAY), 4, DATE_SUB(DATE_SUB(CURDATE(), INTERVAL 1 YEAR), INTERVAL 6 MONTH),
 12000, 'InService', 2),

('ТА-004 Аэропорт', 'SN-004', 'INV-004', 'VM-2000', 'VendingTech', 'Both',
 'г. Москва, аэропорт Домодедово, терминал 1', 1, 1, 4,
 DATE_SUB(DATE_SUB(CURDATE(), INTERVAL 1 YEAR), INTERVAL 6 MONTH), DATE_SUB(DATE_SUB(CURDATE(), INTERVAL 1 YEAR), INTERVAL 5 MONTH), NULL, 12,
 DATE_ADD(CURDATE(), INTERVAL 20 DAY), 2, DATE_SUB(DATE_SUB(CURDATE(), INTERVAL 1 YEAR), INTERVAL 5 MONTH),
 10000, 'Broken', NULL);

-- Товары
INSERT INTO Products (Name, Description, Price, MinStockLevel, AverageDailySales) VALUES
('Кофе эспрессо', 'Крепкий кофе эспрессо, 200мл', 80.00, 10, 25.5),
('Кофе капучино', 'Кофе с молоком и пенкой, 250мл', 120.00, 10, 30.2),
('Кофе латте', 'Кофе с большим количеством молока, 300мл', 130.00, 8, 20.1),
('Чай черный', 'Черный чай, 200мл', 60.00, 15, 15.3),
('Чай зеленый', 'Зеленый чай, 200мл', 60.00, 15, 12.5),
('Горячий шоколад', 'Горячий шоколад, 250мл', 100.00, 10, 18.7),
('Вода минеральная', 'Минеральная вода, 500мл', 50.00, 20, 40.2),
('Кола', 'Газированный напиток, 330мл', 90.00, 15, 35.8);

-- Наличие товаров в аппаратах
INSERT INTO MachineProducts (VendingMachineId, ProductId, Quantity, SlotNumber) VALUES
(1, 1, 50, 1), (1, 2, 45, 2), (1, 3, 40, 3), (1, 4, 30, 4),
(2, 1, 60, 1), (2, 2, 50, 2), (2, 5, 35, 3), (2, 6, 25, 4),
(3, 1, 20, 1), (3, 2, 15, 2), (3, 7, 10, 3), (3, 8, 5, 4),
(4, 1, 0, 1), (4, 2, 0, 2);

-- Продажи
INSERT INTO Sales (VendingMachineId, ProductId, Quantity, UnitPrice, TotalAmount, PaymentMethod, SaleDateTime) VALUES
(1, 1, 1, 80.00, 80.00, 'Card', DATE_SUB(NOW(), INTERVAL 5 DAY)),
(1, 2, 1, 120.00, 120.00, 'Cash', DATE_SUB(NOW(), INTERVAL 4 DAY)),
(1, 1, 2, 80.00, 160.00, 'Card', DATE_SUB(NOW(), INTERVAL 3 DAY)),
(2, 1, 1, 80.00, 80.00, 'Card', DATE_SUB(NOW(), INTERVAL 2 DAY)),
(2, 2, 1, 120.00, 120.00, 'QR', DATE_SUB(NOW(), INTERVAL 1 DAY)),
(1, 3, 1, 130.00, 130.00, 'Card', NOW());

-- Обслуживание
INSERT INTO Maintenance (VendingMachineId, MaintenanceDate, MaintenanceType, Description, PerformedByUserId, DurationHours) VALUES
(1, DATE_SUB(NOW(), INTERVAL 2 MONTH), 'Planned', 'Плановое ТО: чистка, проверка работы, пополнение товаров', 3, 2.0),
(2, DATE_SUB(NOW(), INTERVAL 1 MONTH), 'Planned', 'Плановое ТО: замена фильтров, пополнение товаров', 3, 3.0),
(3, DATE_SUB(NOW(), INTERVAL 5 DAY), 'Emergency', 'Аварийное обслуживание: замена сломанного механизма выдачи', 4, 4.0);

-- Заявки на обслуживание
INSERT INTO ServiceRequests (VendingMachineId, RequestType, Priority, Status, AssignedToUserId, ScheduledDate, ScheduledTime, Description) VALUES
(1, 'Planned', 0, 'Assigned', 3, DATE_ADD(CURDATE(), INTERVAL 7 DAY), '10:00:00', 'Плановое техническое обслуживание'),
(2, 'Planned', 0, 'New', NULL, DATE_ADD(CURDATE(), INTERVAL 10 DAY), '14:00:00', 'Плановое техническое обслуживание'),
(4, 'Emergency', 2, 'Assigned', 4, CURDATE(), '09:00:00', 'Аварийный ремонт - аппарат не работает');

-- Компетенции сотрудников
INSERT INTO EmployeeCompetencies (UserId, MachineModel) VALUES
(3, 'VM-2000'),
(3, 'VM-1500'),
(4, 'VM-2000'),
(4, 'VM-3000');

-- Новости
INSERT INTO News (Title, Content, AuthorId, IsPublished) VALUES
('Обновление системы', 'Выпущена новая версия системы управления вендинговыми аппаратами с улучшенным интерфейсом', 1, TRUE),
('Новые модели аппаратов', 'В сеть добавлены новые модели торговых аппаратов VM-3000 с улучшенными характеристиками', 1, TRUE),
('Плановое обслуживание', 'Напоминаем о необходимости проведения планового технического обслуживания всех аппаратов', 1, TRUE);

-- Обновление общей выручки аппаратов
UPDATE VendingMachines vm
SET TotalRevenue = (
    SELECT COALESCE(SUM(TotalAmount), 0)
    FROM Sales s
    WHERE s.VendingMachineId = vm.Id
);
