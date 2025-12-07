-- Скрипт для полной очистки и перезагрузки базы данных
-- ВНИМАНИЕ: Этот скрипт удалит ВСЕ данные!
-- MySQL версия

USE VendingSystemDB;

-- Отключаем проверку внешних ключей
SET FOREIGN_KEY_CHECKS = 0;

-- Удаляем все данные из таблиц (в правильном порядке из-за внешних ключей)
TRUNCATE TABLE Sales;
TRUNCATE TABLE MachineProducts;
TRUNCATE TABLE Maintenance;
TRUNCATE TABLE ServiceRequestStatusHistory;
TRUNCATE TABLE ServiceRequests;
TRUNCATE TABLE InspectionProtocols;
TRUNCATE TABLE Notifications;
TRUNCATE TABLE StatusHistory;
TRUNCATE TABLE EmployeeCompetencies;
TRUNCATE TABLE News;
TRUNCATE TABLE VendingMachines;
TRUNCATE TABLE Users;
TRUNCATE TABLE Modems;
TRUNCATE TABLE Products;
TRUNCATE TABLE Companies;
TRUNCATE TABLE Countries;

-- Сбрасываем AUTO_INCREMENT
ALTER TABLE Sales AUTO_INCREMENT = 1;
ALTER TABLE MachineProducts AUTO_INCREMENT = 1;
ALTER TABLE Maintenance AUTO_INCREMENT = 1;
ALTER TABLE ServiceRequestStatusHistory AUTO_INCREMENT = 1;
ALTER TABLE ServiceRequests AUTO_INCREMENT = 1;
ALTER TABLE InspectionProtocols AUTO_INCREMENT = 1;
ALTER TABLE Notifications AUTO_INCREMENT = 1;
ALTER TABLE StatusHistory AUTO_INCREMENT = 1;
ALTER TABLE EmployeeCompetencies AUTO_INCREMENT = 1;
ALTER TABLE News AUTO_INCREMENT = 1;
ALTER TABLE VendingMachines AUTO_INCREMENT = 1;
ALTER TABLE Users AUTO_INCREMENT = 1;
ALTER TABLE Modems AUTO_INCREMENT = 1;
ALTER TABLE Products AUTO_INCREMENT = 1;
ALTER TABLE Companies AUTO_INCREMENT = 1;
ALTER TABLE Countries AUTO_INCREMENT = 1;

-- Включаем проверку внешних ключей обратно
SET FOREIGN_KEY_CHECKS = 1;

SELECT 'Database cleared successfully!' as Result;
SELECT 'Now run InsertTestData.sql and InsertExtendedTestData.sql' as NextStep;

