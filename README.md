# Система управления вендинговыми аппаратами

Комплексная информационная система для управления сетью торговых автоматов с поддержкой мониторинга, планирования обслуживания и аналитики продаж.

## Описание

Система предназначена для автоматизации управления сетью вендинговых аппаратов и включает:
- Мониторинг состояния аппаратов в реальном времени
- Управление запасами и товарами
- Планирование и учет обслуживания
- Аналитику продаж и отчетность
- Распределение задач между инженерами
- Протоколы осмотра и технического обслуживания

## Структура проекта

```
VendingSystem/
├── src/
│   ├── VendingSystem.Database/      # SQL скрипты для MySQL
│   ├── VendingSystem.API/            # REST API (ASP.NET Core)
│   ├── VendingSystem.Desktop/        # Desktop приложение (WPF)
│   ├── VendingSystem.Web/            # Web модуль (ASP.NET Core MVC)
│   └── VendingSystem.Mobile/         # Мобильное приложение (.NET MAUI)
├── Postman/                          # Postman коллекция для тестирования API
└── VendingSystem.sln                 # Solution файл
```

## Технологии

### Backend
- **.NET 8.0** - платформа разработки
- **ASP.NET Core** - веб-фреймворк
- **Entity Framework Core** - ORM
- **JWT Authentication** - авторизация
- **Swagger** - документация API

### Database
- **MySQL 8.0** - система управления базами данных
- Нормализация до 3НФ
- Триггеры для автоматического логирования

### Desktop
- **WPF** - пользовательский интерфейс
- **Material Design** - дизайн-система
- **MVVM** - архитектурный паттерн

### Web
- **ASP.NET Core MVC** - веб-фреймворк
- **Razor Views** - шаблоны представлений
- **EPPlus** - работа с Excel файлами
- **CsvHelper** - работа с CSV файлами

### Mobile
- **.NET MAUI** - кроссплатформенный фреймворк
- **SQLite** - локальная база данных
- **MVVM** - архитектурный паттерн

## Основные возможности

### API
- RESTful API с JWT авторизацией
- Swagger документация
- Валидация данных
- Мониторинг состояния торговых аппаратов
- Управление пользователями, компаниями, товарами
- Обработка заявок на обслуживание
- Протоколы осмотра

### Desktop приложение (Франчайзер)
- Авторизация с JWT токенами
- Главная страница с аналитикой продаж
- Монитор торговых аппаратов с фильтрами
- Администрирование:
  - Торговые аппараты (CRUD)
  - Компании (CRUD)
  - Пользователи (CRUD)
  - Модемы (CRUD)
  - Товары (CRUD)
- Система push-уведомлений
- Экспорт данных (CSV, PDF, HTML)
- Инвентаризация

### Web модуль (Франчайзер)
- Загрузка данных из Excel/CSV файлов
- Календарь обслуживания с цветовой индикацией
- График работ с автоматическим распределением задач
- Просмотр и управление заявками на обслуживание

### Mobile приложение (Инженеры)
- Авторизация
- Просмотр назначенных нарядов
- Принятие/отклонение нарядов
- Заполнение протоколов осмотра
- Фото/видео документирование
- Оффлайн режим с синхронизацией
- Локальное хранение данных (SQLite)

## Требования

### Обязательные
- **.NET 8.0 SDK** - [Скачать](https://dotnet.microsoft.com/download/dotnet/8.0)
- **MySQL 8.0 или выше** - [Скачать](https://dev.mysql.com/downloads/mysql/)
- **Visual Studio 2022** (рекомендуется) или любой редактор кода

### Для Mobile приложения
- **Visual Studio 2022** с рабочей нагрузкой ".NET Multi-platform App UI development"
- **Android SDK** (для Android сборки)
- **Xcode** (для iOS сборки, только на macOS)

## Установка и настройка

### 1. Клонирование репозитория

```bash
git clone <repository-url>
cd VendingSystem
```

### 2. Настройка базы данных

#### Вариант A: Через MySQL Workbench
1. Откройте MySQL Workbench
2. Выполните скрипт `src/VendingSystem.Database/Scripts/CreateDatabase.sql`
3. Выполните скрипт `src/VendingSystem.Database/Scripts/InsertTestData.sql`
4. (Опционально) Выполните `src/VendingSystem.Database/Scripts/InsertExtendedTestData.sql`

#### Вариант B: Через командную строку
```bash
mysql -u root -p < src/VendingSystem.Database/Scripts/CreateDatabase.sql
mysql -u root -p < src/VendingSystem.Database/Scripts/InsertTestData.sql
mysql -u root -p < src/VendingSystem.Database/Scripts/InsertExtendedTestData.sql
```

### 3. Настройка строк подключения

#### API
Откройте `src/VendingSystem.API/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=VendingSystemDB;User=root;Password=ВАШ_ПАРОЛЬ;"
  }
}
```

#### Web модуль
Откройте `src/VendingSystem.Web/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=VendingSystemDB;User=root;Password=ВАШ_ПАРОЛЬ;"
  },
  "ApiBaseUrl": "http://localhost:5000/api/"
}
```

#### Mobile приложение
Откройте `src/VendingSystem.Mobile/Services/ApiService.cs` и измените:
```csharp
private const string ApiBaseUrl = "http://localhost:5000/api/";
// Для Android эмулятора: "http://10.0.2.2:5000/api/"
// Для физического устройства: "http://ВАШ_IP:5000/api/"
```

## Запуск приложений

### ⚠️ ВАЖНО: Порядок запуска

1. **MySQL** - убедитесь, что сервер запущен
2. **API** - запустите первым
3. **Desktop/Web/Mobile** - запустите после API

### Запуск через Visual Studio

1. Откройте `VendingSystem.sln`
2. Правый клик на решение → **Properties** → **Startup Project**
3. Выберите **Multiple startup projects**
4. Установите:
   - `VendingSystem.API` → **Start**
   - `VendingSystem.Desktop` → **Start** (или `VendingSystem.Web`)
5. Нажмите **F5**

### Запуск через командную строку

**Терминал 1 - API:**
```bash
cd src/VendingSystem.API
dotnet restore
dotnet run
```

**Терминал 2 - Desktop:**
```bash
cd src/VendingSystem.Desktop
dotnet restore
dotnet run
```

**Терминал 3 - Web (опционально):**
```bash
cd src/VendingSystem.Web
dotnet restore
dotnet run
```

**Терминал 4 - Mobile (только через Visual Studio):**
.NET MAUI проекты должны собираться в Visual Studio 2022.

## Адреса приложений

- **API HTTP**: http://localhost:5000
- **API HTTPS**: https://localhost:7000
- **Swagger UI**: http://localhost:5000/swagger
- **Web**: http://localhost:5001
- **Desktop**: Запускается как отдельное приложение

## Тестовые данные

После выполнения скриптов будут созданы следующие тестовые пользователи:

### Пользователи
- **Администратор**: `admin@vending.ru` / `Password123!`
- **Франчайзер**: `ivanov@vending.ru` / `Password123!`
- **Инженеры**: 
  - `petrov@vending.ru` / `Password123!`
  - `sidorov@vending.ru` / `Password123!`
  - `kuznetsov@vending.ru` / `Password123!`
  - `morozov@vending.ru` / `Password123!`
  - `volkov@vending.ru` / `Password123!`

### Данные
- 8 торговых аппаратов
- 8 товаров
- 20+ продаж
- 3 компании
- 4 модема
- 17 записей обслуживания
- 13 заявок на обслуживание

## API Документация

После запуска API доступна интерактивная документация Swagger:
- **Swagger UI**: http://localhost:5000/swagger

Также доступна Postman коллекция в папке `Postman/VendingSystem_API.postman_collection.json`.

### Основные эндпоинты

- `POST /api/auth/login` - Авторизация
- `GET /api/vendingmachines` - Список торговых аппаратов
- `GET /api/monitoring` - Мониторинг состояния аппаратов
- `GET /api/servicerequests` - Заявки на обслуживание
- `POST /api/inspectionprotocols` - Создание протокола осмотра

## Структура базы данных

База данных MySQL нормализована до 3НФ и включает:

### Основные таблицы
- `VendingMachines` - торговые аппараты
- `Products` - товары
- `Sales` - продажи
- `Users` - пользователи
- `Companies` - компании (франчайзи)
- `Modems` - модемы для связи

### Обслуживание
- `Maintenance` - записи обслуживания
- `ServiceRequests` - заявки на обслуживание
- `InspectionProtocols` - протоколы осмотра
- `ServiceRequestStatusHistory` - история изменений заявок

### Вспомогательные
- `Countries` - страны
- `MachineProducts` - наличие товаров в аппаратах
- `StatusHistory` - история изменений статусов
- `Notifications` - уведомления
- `News` - новости

## Разработка

### Восстановление зависимостей

```bash
dotnet restore
```

### Сборка проекта

```bash
dotnet build
```

### Запуск тестов

```bash
dotnet test
```

### Очистка проекта

```bash
dotnet clean
```

## Лицензия

Проект создан в образовательных целях.
