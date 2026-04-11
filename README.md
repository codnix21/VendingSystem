# Система управления вендинговыми аппаратами
Базовый функционал функционирует, но еще много чего дорабатывать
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

## Устранение неполадок

### Проблемы с Mobile приложением (.NET MAUI)

#### Ошибка: "InitializeComponent не существует в текущем контексте"

**ПРОБЛЕМА**: Проект собирается для "Any CPU" вместо конкретной платформы (Android/Windows/iOS).

**ВАЖНО**: В .NET MAUI при использовании меню "Сборка → Собрать решение" проект может собираться для "Any CPU", что не поддерживается. Используйте **"Запустить" (F5)** или собирайте проект через командную строку с указанием конкретной платформы.

**РЕШЕНИЕ - ПРОСТЫЕ ШАГИ:**

**ШАГ 1: Установите проект как запускаемый**
1. В **обозревателе решений** (слева) щелкните правой кнопкой мыши на проекте **`VendingSystem.Mobile`**
2. Выберите **"Установить как проект запуска"** (Set as Startup Project)

**ШАГ 2: Выберите платформу через Configuration Manager**
1. В меню Visual Studio выберите **"Сборка"** (Build) → **"Диспетчер конфигураций"** (Configuration Manager)
2. В открывшемся окне найдите проект **`VendingSystem.Mobile`** в списке
3. В колонке **"Платформа"** (Platform) для этого проекта щелкните на выпадающий список
4. Если там только "Any CPU", выберите **"Создать..."** (New...)
5. В новом окне:
   - **Тип платформы**: выберите **"x64"** или **"x86"**
   - Или выберите **"Копировать из"** → **"Any CPU"** и назовите **"Android"**
6. Нажмите **OK**
7. В Configuration Manager выберите созданную платформу для проекта `VendingSystem.Mobile`
8. Нажмите **Закрыть**

**ШАГ 3: Выберите профиль запуска (Launch Profile)**
1. Посмотрите на **верхнюю панель инструментов** Visual Studio
2. Найдите выпадающий список рядом с зеленой кнопкой запуска (▶)
3. **Щелкните на нем** - должен открыться список с эмуляторами/устройствами
4. Выберите:
   - Для Android: **"Pixel 2 - API 35"** или другой эмулятор
   - Для Windows: **"Windows Machine"**
   - Для iOS: симулятор iOS
5. Если списка нет или он пустой:
   - Щелкните правой кнопкой на проекте `VendingSystem.Mobile`
   - Выберите **"Свойства"** (Properties)
   - Перейдите на вкладку **"Отладка"** или **"MAUI"**
   - Найдите раздел **"Профили запуска"** (Launch Profiles)
   - Выберите или создайте профиль для нужной платформы

**ШАГ 4: Пересоберите проект ПРАВИЛЬНЫМ способом**

**ВАЖНО**: Не используйте "Сборка → Собрать решение" - это может собрать проект для "Any CPU"!

**Вариант A: Используйте "Запустить" (F5)**
1. Убедитесь, что выбран правильный профиль запуска (эмулятор Android)
2. Нажмите **F5** или кнопку **▶ Запустить**
3. Visual Studio автоматически соберет проект для правильной платформы

**Вариант B: Соберите через командную строку**
Откройте PowerShell или командную строку в папке проекта и выполните:
```powershell
cd src\VendingSystem.Mobile
dotnet build -f net8.0-android -c Debug
```

**Вариант C: Используйте "Сборка" только после выбора профиля**
1. Сначала выберите профиль запуска (эмулятор Android) в верхней панели
2. Затем используйте **Сборка → Пересобрать решение**

**ШАГ 5: Проверьте результат**
В окне вывода должно быть:
- ✅ Правильно: `Конфигурация: Debug net8.0-android` (или другая платформа)
- ❌ Неправильно: `Конфигурация: Debug Any CPU`

**Если все еще не работает:**

- Закройте Visual Studio
- Удалите папки `obj` и `bin` в `src\VendingSystem.Mobile` вручную
- Откройте Visual Studio снова
- Повторите шаги выше

**Вариант 2: Очистка и пересборка в Visual Studio**
1. В Visual Studio 2022: **Сборка** → **Очистить решение**
2. Закройте Visual Studio
3. Удалите папки `obj` и `bin` в проекте `VendingSystem.Mobile` вручную
4. Откройте Visual Studio снова
5. **Сборка** → **Пересобрать решение**

**Вариант 3: Проверка свойств XAML файлов**
1. В **Обозревателе решений** щелкните правой кнопкой на каждом XAML файле
2. Выберите **Свойства**
3. Убедитесь, что **Действие сборки** установлено на `MauiXaml`
4. Если нет - измените на `MauiXaml` и сохраните

**Вариант 4: Установка рабочих нагрузок MAUI**
```bash
dotnet workload restore
dotnet workload install maui
```

**Вариант 5: Перезапуск Visual Studio**
Иногда простой перезапуск Visual Studio 2022 решает проблему с генерацией кода XAML.

#### Ошибка: "Программа не содержит статического метода Main"

В .NET MAUI метод `Main` генерируется автоматически. Если возникает эта ошибка:
- Убедитесь, что файл `Program.cs` отсутствует (его не должно быть в MAUI проекте)
- Убедитесь, что `MauiProgram.cs` содержит метод `CreateMauiApp()`
- Пересоберите проект в Visual Studio 2022

#### Ошибка: "Не удалось запустить эмулятор с использованием режима GPU узла"

При запуске Android эмулятора:
1. Обновите драйверы видеокарты
2. Или измените настройки AVD:
   - Откройте Android Device Manager
   - Выберите эмулятор → Edit
   - Advanced Settings → Graphics: Software - GLES 2.0
   - Или установите параметр `hw.gpu.mode=off` в конфигурации эмулятора

#### Проблемы с подключением к API

**Для Android эмулятора:**
```csharp
// В ApiService.cs используйте:
private const string ApiBaseUrl = "http://10.0.2.2:5000/api/";
```

**Для физического устройства:**
```csharp
// В ApiService.cs используйте IP адрес вашего компьютера:
private const string ApiBaseUrl = "http://192.168.1.XXX:5000/api/";
```

**Для Windows:**
```csharp
private const string ApiBaseUrl = "http://localhost:5000/api/";
```

### Проблемы с базой данных

#### Ошибка подключения к MySQL

1. Убедитесь, что MySQL сервер запущен
2. Проверьте строку подключения в `appsettings.json`
3. Убедитесь, что пользователь имеет права доступа к базе данных

#### Ошибка: "Foreign key constraint fails"

При загрузке тестовых данных убедитесь, что скрипты выполняются в правильном порядке:
1. `CreateDatabase.sql` - создание структуры
2. `InsertTestData.sql` - базовые данные
3. `InsertExtendedTestData.sql` - расширенные данные

### Проблемы с API

#### Ошибка 401 Unauthorized

- Проверьте, что токен JWT не истек (по умолчанию 60 минут)
- Выполните повторный вход через `/api/auth/login`

#### Ошибка CORS

Если возникают проблемы с CORS при работе с Web или Mobile приложениями:
- Убедитесь, что в `Program.cs` API настроен CORS:
```csharp
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
```

## Лицензия

Проект создан в образовательных целях.
