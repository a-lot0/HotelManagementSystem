# 🏨 Гостиничная система (Hotel Management System)

## 📌 Описание проекта

Консольное приложение для управления гостиницей, разработанное на платформе **.NET 8** с использованием **SQL Server** и **ADO.NET**. Система автоматизирует ключевые процессы гостиничного бизнеса: управление гостями, номерами, бронированиями, заселением и выселением, а также формирование отчетов и статистики.

---

## 🚀 Основной функционал

| Раздел | Функции |
|--------|---------|
| **Гости** | Добавление, просмотр, редактирование, удаление, поиск |
| **Номера** | Добавление, просмотр, редактирование, удаление, список свободных |
| **Бронирования** | Создание, просмотр, отмена, заселение, выселение |
| **Услуги** | Добавление, просмотр |
| **Отчеты** | 7 видов отчетов через представления |
| **Поиск** | Глобальный поиск по гостям, бронированиям, номерам |

---

## 🛠 Технологии

- **Язык программирования:** C# (.NET 8)
- **СУБД:** Microsoft SQL Server
- **Доступ к данным:** ADO.NET
- **Хранимые процедуры:** 5 шт.
- **Представления (VIEWS):** 7 шт.
- **Триггеры:** 2 шт.

---

## 📊 Структура базы данных

### Таблицы (11 шт.)

| Таблица | Описание |
|---------|----------|
| Guests | Гости отеля |
| RoomCategories | Категории номеров |
| Rooms | Номера |
| Bookings | Бронирования |
| StayRecords | Записи о проживании |
| Services | Дополнительные услуги |
| OrderServices | Заказанные услуги |
| Payments | Платежи |
| Employees | Сотрудники |
| Users | Пользователи системы |
| AuditLog | Журнал аудита |

### Представления (7 шт.)

| Представление | Описание |
|---------------|----------|
| v_AvailableRooms | Свободные номера |
| v_RoomOccupancy | Текущая загрузка номеров |
| v_LoyalGuests | Постоянные гости |
| v_DailyRevenue | Ежедневные доходы |
| v_MonthlyStats | Месячная статистика |
| v_GuestHistory | История гостя |
| v_ServiceRevenue | Доходы по услугам |

### Хранимые процедуры (5 шт.)

| Процедура | Описание |
|-----------|----------|
| sp_GetAvailableRooms | Проверка свободных номеров на даты |
| sp_CreateBooking | Создание бронирования |
| sp_CheckIn | Заселение гостя |
| sp_CheckOut | Выселение гостя |
| sp_CancelBooking | Отмена бронирования |

---

## ⚙️ Установка и запуск

### 1. Клонирование репозитория

```bash
git clone https://github.com/your-username/HotelManagementSystem.git
cd HotelManagementSystem

### 2. Создание базы данных

Откройте SQL Server Management Studio и выполните скрипт:

```sql
-- Выполните файл Database/init.sql
-- Или скопируйте содержимое и выполните в SSMS
### 3. Настройка подключения
Откройте файл ConsoleApp/DatabaseHelper.cs и измените строку подключения:

```csharp
private static string connectionString = 
    "Server=ВАШ_СЕРВЕР;Database=HotelDB;Integrated Security=True;TrustServerCertificate=True;";
Примеры:

```csharp
// Для LocalDB (Visual Studio)
"Server=(localdb)\\MSSQLLocalDB;Database=HotelDB;Integrated Security=True;"

// Для SQL Server Express
"Server=.\\SQLEXPRESS;Database=HotelDB;Integrated Security=True;"

// Для полного SQL Server
"Server=localhost;Database=HotelDB;Integrated Security=True;"

// С логином и паролем
"Server=localhost;Database=HotelDB;User Id=sa;Password=YourPassword;"

### 4. Запуск приложения

```bash
cd ConsoleApp
dotnet run
Или откройте решение в Visual Studio и нажмите Ctrl + F5.

### Структура проекта

HotelManagementSystem/
│
├── Database/
│   └── init.sql                    # Полный SQL скрипт
│
├── ConsoleApp/
│   ├── Program.cs                  # Главный код приложения
│   ├── DatabaseHelper.cs           # Класс для работы с БД
│   └── HotelConsoleApp.csproj      # Файл проекта
│
├── Screenshots/                    # Скриншоты работы
│   ├── 01_main_menu.png
│   ├── 02_guests_list.png
│   ├── 03_rooms_list.png
│   ├── 04_create_booking.png
│   ├── 05_available_rooms.png
│   ├── 06_monthly_stats.png
│   └── 07_search.png
│
├── Report/
│   └── Отчет_по_практике.docx      # Отчет по практике
│
└── README.md                       # Этот файл

### Требования

.NET 8 SDK
Microsoft SQL Server (2019+)
SQL Server Management Studio (опционально)