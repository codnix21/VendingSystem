-- Скрипт для очистки дубликатов и исправления данных
-- MySQL версия

USE VendingSystemDB;

-- Отключаем проверку внешних ключей временно
SET FOREIGN_KEY_CHECKS = 0;

-- 1. Исправляем опечатку в товарах
UPDATE Products 
SET Name = 'Чай зеленый' 
WHERE Name = 'Чай зеленый1';

-- 2. Очищаем дубликаты компаний
-- Сначала обновляем ссылки на дубликаты компаний на правильные ID
-- Оставляем только первые 3 компании (ID 1, 2, 3)

-- Обновляем VendingMachines
UPDATE VendingMachines 
SET CompanyId = 1 
WHERE CompanyId IN (4, 7, 10, 13, 16, 19, 22, 25);

UPDATE VendingMachines 
SET CompanyId = 2 
WHERE CompanyId IN (5, 8, 11, 14, 17, 20, 23, 26);

UPDATE VendingMachines 
SET CompanyId = 3 
WHERE CompanyId IN (6, 9, 12, 15, 18, 21, 24, 27);

-- Обновляем Users
UPDATE Users 
SET CompanyId = 1 
WHERE CompanyId IN (4, 7, 10, 13, 16, 19, 22, 25);

UPDATE Users 
SET CompanyId = 2 
WHERE CompanyId IN (5, 8, 11, 14, 17, 20, 23, 26);

UPDATE Users 
SET CompanyId = 3 
WHERE CompanyId IN (6, 9, 12, 15, 18, 21, 24, 27);

-- Удаляем дубликаты компаний
DELETE FROM Companies 
WHERE Id NOT IN (1, 2, 3);

-- Сбрасываем AUTO_INCREMENT для Companies
ALTER TABLE Companies AUTO_INCREMENT = 4;

-- Включаем проверку внешних ключей обратно
SET FOREIGN_KEY_CHECKS = 1;

-- Проверяем результат
SELECT 'Companies after cleanup:' as Info;
SELECT COUNT(*) as CompanyCount FROM Companies;
SELECT Id, Name FROM Companies ORDER BY Id;

SELECT 'Products fixed:' as Info;
SELECT Id, Name FROM Products WHERE Name LIKE '%зеленый%';

