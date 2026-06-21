using Microsoft.Data.SqlClient;

namespace HotelConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   ГОСТИНИЧНАЯ СИСТЕМА");
            Console.WriteLine("========================================");
            Console.ResetColor();

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✓ Подключение к базе данных успешно!");
                Console.ResetColor();

                var count = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Guests");
                Console.WriteLine($"Гостей в базе: {count}");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Ошибка подключения: {ex.Message}");
                Console.ResetColor();
                Console.WriteLine("\nПроверьте строку подключения в DatabaseHelper.cs");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
            MainMenu();
        }

        // ============================================================
        // ГЛАВНОЕ МЕНЮ
        // ============================================================

        static void MainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("========================================");
                Console.WriteLine("   ГОСТИНИЧНАЯ СИСТЕМА - ГЛАВНОЕ МЕНЮ");
                Console.WriteLine("========================================");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine("1. Управление гостями");
                Console.WriteLine("2. Управление номерами");
                Console.WriteLine("3. Управление бронированиями");
                Console.WriteLine("4. Управление услугами");
                Console.WriteLine("5. Отчеты и статистика");
                Console.WriteLine("6. Поиск");
                Console.WriteLine("0. Выход");
                Console.WriteLine();
                Console.Write("Выберите пункт: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": GuestMenu(); break;
                    case "2": RoomMenu(); break;
                    case "3": BookingMenu(); break;
                    case "4": ServiceMenu(); break;
                    case "5": ReportMenu(); break;
                    case "6": GlobalSearch(); break;
                    case "0":
                        Console.WriteLine("До свидания!");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Нажмите Enter...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // ============================================================
        // УПРАВЛЕНИЕ ГОСТЯМИ
        // ============================================================

        static void GuestMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("========================================");
                Console.WriteLine("   УПРАВЛЕНИЕ ГОСТЯМИ");
                Console.WriteLine("========================================");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine("1. Список всех гостей");
                Console.WriteLine("2. Добавить гостя");
                Console.WriteLine("3. Редактировать гостя");
                Console.WriteLine("4. Удалить гостя");
                Console.WriteLine("5. Найти гостя");
                Console.WriteLine("0. Назад");
                Console.WriteLine();
                Console.Write("Выберите пункт: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ShowAllGuests(); break;
                    case "2": AddGuest(); break;
                    case "3": EditGuest(); break;
                    case "4": DeleteGuest(); break;
                    case "5": FindGuest(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Неверный выбор. Нажмите Enter...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ShowAllGuests()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   СПИСОК ВСЕХ ГОСТЕЙ");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();

            string sql = @"
                SELECT GuestID, FirstName, LastName, Email, Phone, LoyaltyLevel, TotalStays, TotalSpent
                FROM Guests
                WHERE IsActive = 1
                ORDER BY LastName, FirstName";

            using var reader = DatabaseHelper.ExecuteReader(sql);

            if (!reader.HasRows)
            {
                Console.WriteLine("Гостей не найдено.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("ID  | Имя                 | Email                  | Телефон        | Уровень | Прож. | Потрачено");
                Console.WriteLine("----|---------------------|------------------------|----------------|---------|-------|-----------");
                Console.ResetColor();

                while (reader.Read())
                {
                    Console.WriteLine($"{reader["GuestID"],-3} | {reader["FirstName"]} {reader["LastName"],-18} | {reader["Email"],-22} | {reader["Phone"],-14} | {reader["LoyaltyLevel"],-7} | {reader["TotalStays"],-5} | {reader["TotalSpent"],-9:F2}");
                }
            }

            reader.Close();
            Console.WriteLine($"\nВсего гостей: {GetTotalCount("Guests")}");
            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadKey();
        }

        static void AddGuest()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   ДОБАВЛЕНИЕ ГОСТЯ");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();

            try
            {
                Console.Write("Имя: ");
                string firstName = Console.ReadLine();

                Console.Write("Фамилия: ");
                string lastName = Console.ReadLine();

                Console.Write("Отчество: ");
                string patronymic = Console.ReadLine();

                Console.Write("Email: ");
                string email = Console.ReadLine();

                Console.Write("Телефон: ");
                string phone = Console.ReadLine();

                Console.Write("Серия паспорта: ");
                string passportSeries = Console.ReadLine();

                Console.Write("Номер паспорта: ");
                string passportNumber = Console.ReadLine();

                Console.Write("Дата рождения (ГГГГ-ММ-ДД): ");
                string birthDate = Console.ReadLine();

                Console.Write("Адрес регистрации: ");
                string address = Console.ReadLine();

                string sql = $@"
                    INSERT INTO Guests (
                        FirstName, LastName, Patronymic, Email, Phone, 
                        PassportSeries, PassportNumber, BirthDate, 
                        RegistrationAddress
                    )
                    VALUES (
                        N'{firstName}', N'{lastName}', N'{patronymic}', '{email}', '{phone}',
                        '{passportSeries}', '{passportNumber}', '{birthDate}',
                        N'{address}'
                    )";

                int rows = DatabaseHelper.ExecuteNonQuery(sql);

                if (rows > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("✓ Гость успешно добавлен!");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Ошибка: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadKey();
        }

        static void EditGuest()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   РЕДАКТИРОВАНИЕ ГОСТЯ");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();

            Console.Write("Введите ID гостя: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный ID");
                Console.ReadKey();
                return;
            }

            var exists = DatabaseHelper.ExecuteScalar($"SELECT COUNT(*) FROM Guests WHERE GuestID = {id} AND IsActive = 1");
            if (Convert.ToInt32(exists) == 0)
            {
                Console.WriteLine("Гость не найден");
                Console.ReadKey();
                return;
            }

            string getSql = $"SELECT * FROM Guests WHERE GuestID = {id}";
            using var reader = DatabaseHelper.ExecuteReader(getSql);
            reader.Read();

            Console.WriteLine($"\nТекущие данные:");
            Console.WriteLine($"Имя: {reader["FirstName"]}");
            Console.WriteLine($"Фамилия: {reader["LastName"]}");
            Console.WriteLine($"Email: {reader["Email"]}");
            Console.WriteLine($"Телефон: {reader["Phone"]}");
            Console.WriteLine($"Уровень: {reader["LoyaltyLevel"]}");
            reader.Close();

            Console.WriteLine("\nВведите новые данные (оставьте пустым чтобы не менять):");
            Console.Write("Имя: ");
            string firstName = Console.ReadLine();
            Console.Write("Фамилия: ");
            string lastName = Console.ReadLine();
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("Телефон: ");
            string phone = Console.ReadLine();
            Console.Write("Уровень (Bronze/Silver/Gold/Platinum): ");
            string loyalty = Console.ReadLine();

            string updateSql = $@"
                UPDATE Guests SET 
                    FirstName = CASE WHEN '{firstName}' = '' THEN FirstName ELSE N'{firstName}' END,
                    LastName = CASE WHEN '{lastName}' = '' THEN LastName ELSE N'{lastName}' END,
                    Email = CASE WHEN '{email}' = '' THEN Email ELSE '{email}' END,
                    Phone = CASE WHEN '{phone}' = '' THEN Phone ELSE '{phone}' END,
                    LoyaltyLevel = CASE WHEN '{loyalty}' = '' THEN LoyaltyLevel ELSE '{loyalty}' END
                WHERE GuestID = {id}";

            int rows = DatabaseHelper.ExecuteNonQuery(updateSql);

            if (rows > 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✓ Гость обновлен!");
                Console.ResetColor();
            }

            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadKey();
        }

        static void DeleteGuest()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   УДАЛЕНИЕ ГОСТЯ");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();

            Console.Write("Введите ID гостя для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный ID");
                Console.ReadKey();
                return;
            }

            string sql = $"UPDATE Guests SET IsActive = 0 WHERE GuestID = {id} AND IsActive = 1";
            int rows = DatabaseHelper.ExecuteNonQuery(sql);

            if (rows > 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✓ Гость удален");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("✗ Гость не найден");
                Console.ResetColor();
            }

            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadKey();
        }

        static void FindGuest()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   ПОИСК ГОСТЯ");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();

            Console.Write("Введите имя или фамилию: ");
            string search = Console.ReadLine();

            string sql = $@"
                SELECT GuestID, FirstName, LastName, Email, Phone, LoyaltyLevel
                FROM Guests
                WHERE IsActive = 1
                  AND (FirstName LIKE '%{search}%' OR LastName LIKE '%{search}%')
                ORDER BY LastName";

            using var reader = DatabaseHelper.ExecuteReader(sql);

            if (!reader.HasRows)
            {
                Console.WriteLine("Гостей не найдено.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("ID  | Имя                 | Email                  | Телефон        | Уровень");
                Console.WriteLine("----|---------------------|------------------------|----------------|---------");
                Console.ResetColor();

                while (reader.Read())
                {
                    Console.WriteLine($"{reader["GuestID"],-3} | {reader["FirstName"]} {reader["LastName"],-18} | {reader["Email"],-22} | {reader["Phone"],-14} | {reader["LoyaltyLevel"]}");
                }
            }

            reader.Close();
            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadKey();
        }

        // ============================================================
        // УПРАВЛЕНИЕ НОМЕРАМИ
        // ============================================================

        static void RoomMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("========================================");
                Console.WriteLine("   УПРАВЛЕНИЕ НОМЕРАМИ");
                Console.WriteLine("========================================");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine("1. Список всех номеров");
                Console.WriteLine("2. Добавить номер");
                Console.WriteLine("3. Редактировать номер");
                Console.WriteLine("4. Удалить номер");
                Console.WriteLine("5. Свободные номера");
                Console.WriteLine("0. Назад");
                Console.WriteLine();
                Console.Write("Выберите пункт: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ShowAllRooms(); break;
                    case "2": AddRoom(); break;
                    case "3": EditRoom(); break;
                    case "4": DeleteRoom(); break;
                    case "5": ShowAvailableRooms(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Неверный выбор. Нажмите Enter...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ShowAllRooms()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   СПИСОК ВСЕХ НОМЕРОВ");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();

            string sql = @"
                SELECT r.RoomID, r.RoomNumber, rc.Name AS Category, r.Floor, 
                       r.Status, r.PricePerNight, r.Capacity
                FROM Rooms r
                JOIN RoomCategories rc ON r.CategoryID = rc.CategoryID
                WHERE r.IsActive = 1
                ORDER BY r.Floor, r.RoomNumber";

            using var reader = DatabaseHelper.ExecuteReader(sql);

            if (!reader.HasRows)
            {
                Console.WriteLine("Номеров не найдено.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("ID  | № номера | Категория     | Этаж | Статус     | Цена    | Мест");
                Console.WriteLine("----|----------|---------------|------|------------|---------|------");
                Console.ResetColor();

                while (reader.Read())
                {
                    Console.WriteLine($"{reader["RoomID"],-3} | {reader["RoomNumber"],-8} | {reader["Category"],-13} | {reader["Floor"],-4} | {reader["Status"],-10} | {reader["PricePerNight"],-7:F2} | {reader["Capacity"],-4}");
                }
            }

            reader.Close();
            Console.WriteLine($"\nВсего номеров: {GetTotalCount("Rooms")}");
            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadKey();
        }

        static void AddRoom()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   ДОБАВЛЕНИЕ НОМЕРА");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();

            try
            {
                Console.WriteLine("Доступные категории:");
                string catSql = "SELECT CategoryID, Name FROM RoomCategories WHERE IsActive = 1";
                using var catReader = DatabaseHelper.ExecuteReader(catSql);
                while (catReader.Read())
                {
                    Console.WriteLine($"  {catReader["CategoryID"]} - {catReader["Name"]}");
                }
                catReader.Close();

                Console.Write("\nВыберите ID категории: ");
                int categoryId = int.Parse(Console.ReadLine());

                Console.Write("Номер комнаты (например 101): ");
                string roomNumber = Console.ReadLine();

                Console.Write("Этаж: ");
                int floor = int.Parse(Console.ReadLine());

                Console.Write("Цена за ночь: ");
                decimal price = decimal.Parse(Console.ReadLine());

                Console.Write("Вместимость: ");
                int capacity = int.Parse(Console.ReadLine());

                string sql = $@"
                    INSERT INTO Rooms (RoomNumber, CategoryID, Floor, PricePerNight, Capacity, Status)
                    VALUES ('{roomNumber}', {categoryId}, {floor}, {price}, {capacity}, 'Available')";

                int rows = DatabaseHelper.ExecuteNonQuery(sql);

                if (rows > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("✓ Номер успешно добавлен!");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Ошибка: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadKey();
        }

        static void EditRoom()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   РЕДАКТИРОВАНИЕ НОМЕРА");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();

            Console.Write("Введите ID номера: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный ID");
                Console.ReadKey();
                return;
            }

            var exists = DatabaseHelper.ExecuteScalar($"SELECT COUNT(*) FROM Rooms WHERE RoomID = {id} AND IsActive = 1");
            if (Convert.ToInt32(exists) == 0)
            {
                Console.WriteLine("Номер не найден");
                Console.ReadKey();
                return;
            }

            string getSql = $"SELECT * FROM Rooms WHERE RoomID = {id}";
            using var reader = DatabaseHelper.ExecuteReader(getSql);
            reader.Read();

            Console.WriteLine($"\nТекущие данные:");
            Console.WriteLine($"Номер: {reader["RoomNumber"]}");
            Console.WriteLine($"Этаж: {reader["Floor"]}");
            Console.WriteLine($"Цена: {reader["PricePerNight"]}");
            Console.WriteLine($"Статус: {reader["Status"]}");
            reader.Close();

            Console.WriteLine("\nВведите новые данные (оставьте пустым чтобы не менять):");
            Console.Write("Цена за ночь: ");
            string price = Console.ReadLine();
            Console.Write("Статус (Available/Booked/Occupied/Cleaning): ");
            string status = Console.ReadLine();

            string updateSql = $@"
                UPDATE Rooms SET 
                    PricePerNight = CASE WHEN '{price}' = '' THEN PricePerNight ELSE {price} END,
                    Status = CASE WHEN '{status}' = '' THEN Status ELSE '{status}' END
                WHERE RoomID = {id}";

            int rows = DatabaseHelper.ExecuteNonQuery(updateSql);

            if (rows > 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✓ Номер обновлен!");
                Console.ResetColor();
            }

            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadKey();
        }

        static void DeleteRoom()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   УДАЛЕНИЕ НОМЕРА");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();

            Console.Write("Введите ID номера для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный ID");
                Console.ReadKey();
                return;
            }

            var bookings = DatabaseHelper.ExecuteScalar(
                $"SELECT COUNT(*) FROM Bookings WHERE RoomID = {id} AND Status IN ('Pending', 'Confirmed', 'Active')");

            if (Convert.ToInt32(bookings) > 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("✗ Нельзя удалить номер с активными бронированиями!");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            string sql = $"UPDATE Rooms SET IsActive = 0 WHERE RoomID = {id}";
            int rows = DatabaseHelper.ExecuteNonQuery(sql);

            if (rows > 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✓ Номер удален");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("✗ Номер не найден");
                Console.ResetColor();
            }

            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadKey();
        }

        static void ShowAvailableRooms()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   СВОБОДНЫЕ НОМЕРА");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();

            string sql = @"
                SELECT r.RoomNumber, rc.Name AS Category, r.Floor, r.PricePerNight, r.Capacity
                FROM Rooms r
                JOIN RoomCategories rc ON r.CategoryID = rc.CategoryID
                WHERE r.Status = 'Available' AND r.IsActive = 1
                ORDER BY r.PricePerNight";

            using var reader = DatabaseHelper.ExecuteReader(sql);

            if (!reader.HasRows)
            {
                Console.WriteLine("Свободных номеров нет.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("№ номера | Категория     | Этаж | Цена    | Мест");
                Console.WriteLine("---------|---------------|------|---------|------");
                Console.ResetColor();

                while (reader.Read())
                {
                    Console.WriteLine($"{reader["RoomNumber"],-8} | {reader["Category"],-13} | {reader["Floor"],-4} | {reader["PricePerNight"],-7:F2} | {reader["Capacity"],-4}");
                }
            }

            reader.Close();
            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadKey();
        }

        // ============================================================
        // УПРАВЛЕНИЕ БРОНИРОВАНИЯМИ
        // ============================================================

        static void BookingMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("========================================");
                Console.WriteLine("   УПРАВЛЕНИЕ БРОНИРОВАНИЯМИ");
                Console.WriteLine("========================================");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine("1. Список всех бронирований");
                Console.WriteLine("2. Создать бронирование");
                Console.WriteLine("3. Отменить бронирование");
                Console.WriteLine("4. Заселить гостя");
                Console.WriteLine("5. Выселить гостя");
                Console.WriteLine("0. Назад");
                Console.WriteLine();
                Console.Write("Выберите пункт: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ShowAllBookings(); break;
                    case "2": CreateBooking(); break;
                    case "3": CancelBooking(); break;
                    case "4": CheckInGuest(); break;
                    case "5": CheckOutGuest(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Неверный выбор. Нажмите Enter...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ShowAllBookings()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   СПИСОК ВСЕХ БРОНИРОВАНИЙ");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();

            string sql = @"
                SELECT b.BookingID, b.BookingNumber, 
                       CONCAT(g.LastName, ' ', g.FirstName) AS Guest,
                       r.RoomNumber, b.CheckInDate, b.CheckOutDate,
                       b.Status, b.TotalAmount
                FROM Bookings b
                JOIN Guests g ON b.GuestID = g.GuestID
                JOIN Rooms r ON b.RoomID = r.RoomID
                WHERE b.IsActive = 1
                ORDER BY b.CreatedAt DESC";

            using var reader = DatabaseHelper.ExecuteReader(sql);

            if (!reader.HasRows)
            {
                Console.WriteLine("Бронирований не найдено.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("ID  | № бронирования | Гость              | Номер | Заезд      | Выезд      | Статус     | Сумма");
                Console.WriteLine("----|----------------|--------------------|-------|------------|------------|------------|--------");
                Console.ResetColor();

                while (reader.Read())
                {
                    Console.WriteLine($"{reader["BookingID"],-3} | {reader["BookingNumber"],-14} | {reader["Guest"],-18} | {reader["RoomNumber"],-5} | {reader["CheckInDate"],-10} | {reader["CheckOutDate"],-10} | {reader["Status"],-10} | {reader["TotalAmount"],-7:F2}");
                }
            }

            reader.Close();
            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadKey();
        }

        static void CreateBooking()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   СОЗДАНИЕ БРОНИРОВАНИЯ");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();

            try
            {
                // Показываем гостей
                Console.WriteLine("Список гостей:");
                string guestSql = "SELECT GuestID, FirstName, LastName FROM Guests WHERE IsActive = 1 ORDER BY LastName";
                using var guestReader = DatabaseHelper.ExecuteReader(guestSql);
                while (guestReader.Read())
                {
                    Console.WriteLine($"  {guestReader["GuestID"]} - {guestReader["LastName"]} {guestReader["FirstName"]}");
                }
                guestReader.Close();

                Console.Write("\nВыберите ID гостя: ");
                int guestId = int.Parse(Console.ReadLine());

                // Показываем свободные номера
                Console.WriteLine("\nСвободные номера:");
                string roomSql = @"
                    SELECT RoomID, RoomNumber, PricePerNight 
                    FROM Rooms 
                    WHERE Status = 'Available' AND IsActive = 1";
                using var roomReader = DatabaseHelper.ExecuteReader(roomSql);
                while (roomReader.Read())
                {
                    Console.WriteLine($"  {roomReader["RoomID"]} - №{roomReader["RoomNumber"]} ({roomReader["PricePerNight"]} руб/ночь)");
                }
                roomReader.Close();

                Console.Write("\nВыберите ID номера: ");
                int roomId = int.Parse(Console.ReadLine());

                Console.Write("Дата заезда (ГГГГ-ММ-ДД): ");
                string checkIn = Console.ReadLine();

                Console.Write("Дата выезда (ГГГГ-ММ-ДД): ");
                string checkOut = Console.ReadLine();

                Console.Write("Количество взрослых: ");
                int adults = int.Parse(Console.ReadLine());

                Console.Write("Количество детей: ");
                int children = int.Parse(Console.ReadLine());

                // Вызываем хранимую процедуру
                string sql = $@"
                    DECLARE @BookingID INT;
                    DECLARE @Total DECIMAL(12,2);
                    
                    EXEC sp_CreateBooking 
                        @GuestID = {guestId},
                        @RoomID = {roomId},
                        @CheckInDate = '{checkIn}',
                        @CheckOutDate = '{checkOut}',
                        @AdultsCount = {adults},
                        @ChildrenCount = {children},
                        @BookingID = @BookingID OUTPUT,
                        @TotalAmount = @Total OUTPUT;
                    
                    SELECT @BookingID AS BookingID, @Total AS Total;";

                using var reader = DatabaseHelper.ExecuteReader(sql);
                if (reader.Read())
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n✓ Бронирование создано!");
                    Console.WriteLine($"  ID бронирования: {reader["BookingID"]}");
                    Console.WriteLine($"  Сумма: {reader["Total"]:F2} руб.");
                    Console.ResetColor();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Ошибка: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadKey();
        }

        static void CancelBooking()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   ОТМЕНА БРОНИРОВАНИЯ");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();

            Console.Write("Введите ID бронирования для отмены: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный ID");
                Console.ReadKey();
                return;
            }

            Console.Write("Причина отмены: ");
            string reason = Console.ReadLine();

            try
            {
                string sql = $"EXEC sp_CancelBooking @BookingID = {id}, @CancelReason = N'{reason}'";
                DatabaseHelper.ExecuteNonQuery(sql);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✓ Бронирование отменено!");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Ошибка: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadKey();
        }

        static void CheckInGuest()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   ЗАСЕЛЕНИЕ ГОСТЯ");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();

            // Показываем подтвержденные бронирования
            Console.WriteLine("Подтвержденные бронирования:");
            string sql = @"
                SELECT b.BookingID, b.BookingNumber, 
                       CONCAT(g.LastName, ' ', g.FirstName) AS Guest,
                       r.RoomNumber, b.CheckInDate, b.CheckOutDate
                FROM Bookings b
                JOIN Guests g ON b.GuestID = g.GuestID
                JOIN Rooms r ON b.RoomID = r.RoomID
                WHERE b.Status = 'Confirmed' AND b.IsActive = 1";

            using var reader = DatabaseHelper.ExecuteReader(sql);
            if (!reader.HasRows)
            {
                Console.WriteLine("Нет подтвержденных бронирований для заселения.");
                reader.Close();
                Console.ReadKey();
                return;
            }

            while (reader.Read())
            {
                Console.WriteLine($"  {reader["BookingID"]} - {reader["Guest"]} (№{reader["RoomNumber"]}) {reader["CheckInDate"]} - {reader["CheckOutDate"]}");
            }
            reader.Close();

            Console.Write("\nВведите ID бронирования для заселения: ");
            if (!int.TryParse(Console.ReadLine(), out int bookingId))
            {
                Console.WriteLine("Неверный ID");
                Console.ReadKey();
                return;
            }

            Console.Write("Введите ID сотрудника (например 2): ");
            int employeeId = int.Parse(Console.ReadLine());

            try
            {
                string spSql = $@"
                    DECLARE @StayID INT;
                    EXEC sp_CheckIn @BookingID = {bookingId}, @EmployeeID = {employeeId}, @StayRecordID = @StayID OUTPUT;
                    SELECT @StayID AS StayID;";

                using var resultReader = DatabaseHelper.ExecuteReader(spSql);
                if (resultReader.Read())
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"✓ Гость заселен! ID записи проживания: {resultReader["StayID"]}");
                    Console.ResetColor();
                }
                resultReader.Close();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Ошибка: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadKey();
        }

        static void CheckOutGuest()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   ВЫСЕЛЕНИЕ ГОСТЯ");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();

            // Показываем активные проживания
            string sql = @"
                SELECT sr.StayRecordID, 
                       CONCAT(g.LastName, ' ', g.FirstName) AS Guest,
                       r.RoomNumber, sr.ActualCheckIn
                FROM StayRecords sr
                JOIN Guests g ON sr.GuestID = g.GuestID
                JOIN Rooms r ON sr.RoomID = r.RoomID
                WHERE sr.Status = 'Active' AND sr.IsActive = 1";

            using var reader = DatabaseHelper.ExecuteReader(sql);
            if (!reader.HasRows)
            {
                Console.WriteLine("Нет активных проживаний для выселения.");
                reader.Close();
                Console.ReadKey();
                return;
            }

            while (reader.Read())
            {
                Console.WriteLine($"  {reader["StayRecordID"]} - {reader["Guest"]} (№{reader["RoomNumber"]}) заселен {reader["ActualCheckIn"]}");
            }
            reader.Close();

            Console.Write("\nВведите ID записи проживания для выселения: ");
            if (!int.TryParse(Console.ReadLine(), out int stayId))
            {
                Console.WriteLine("Неверный ID");
                Console.ReadKey();
                return;
            }

            Console.Write("Введите ID сотрудника (например 2): ");
            int employeeId = int.Parse(Console.ReadLine());

            try
            {
                string spSql = $@"
                    DECLARE @Final DECIMAL(12,2);
                    EXEC sp_CheckOut @StayRecordID = {stayId}, @EmployeeID = {employeeId}, @FinalAmount = @Final OUTPUT;
                    SELECT @Final AS Final;";

                using var resultReader = DatabaseHelper.ExecuteReader(spSql);
                if (resultReader.Read())
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"✓ Гость выселен! Итоговая сумма: {resultReader["Final"]:F2} руб.");
                    Console.ResetColor();
                }
                resultReader.Close();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Ошибка: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadKey();
        }

        // ============================================================
        // УПРАВЛЕНИЕ УСЛУГАМИ
        // ============================================================

        static void ServiceMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("========================================");
                Console.WriteLine("   УПРАВЛЕНИЕ УСЛУГАМИ");
                Console.WriteLine("========================================");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine("1. Список всех услуг");
                Console.WriteLine("2. Добавить услугу");
                Console.WriteLine("0. Назад");
                Console.WriteLine();
                Console.Write("Выберите пункт: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ShowAllServices(); break;
                    case "2": AddService(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Неверный выбор. Нажмите Enter...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ShowAllServices()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   СПИСОК УСЛУГ");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();

            string sql = "SELECT ServiceID, Name, Code, Price, Category FROM Services WHERE IsActive = 1 ORDER BY Category";

            using var reader = DatabaseHelper.ExecuteReader(sql);

            if (!reader.HasRows)
            {
                Console.WriteLine("Услуг не найдено.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("ID  | Название                 | Код      | Цена    | Категория");
                Console.WriteLine("----|--------------------------|----------|---------|-----------");
                Console.ResetColor();

                while (reader.Read())
                {
                    Console.WriteLine($"{reader["ServiceID"],-3} | {reader["Name"],-24} | {reader["Code"],-8} | {reader["Price"],-7:F2} | {reader["Category"]}");
                }
            }

            reader.Close();
            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadKey();
        }

        static void AddService()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   ДОБАВЛЕНИЕ УСЛУГИ");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();

            try
            {
                Console.Write("Название услуги: ");
                string name = Console.ReadLine();

                Console.Write("Код услуги: ");
                string code = Console.ReadLine();

                Console.Write("Цена: ");
                decimal price = decimal.Parse(Console.ReadLine());

                Console.Write("Категория (Food/Transport/Excursion/Wellness/Other): ");
                string category = Console.ReadLine();

                string sql = $@"
                    INSERT INTO Services (Name, Code, Price, Category)
                    VALUES (N'{name}', '{code}', {price}, '{category}')";

                int rows = DatabaseHelper.ExecuteNonQuery(sql);

                if (rows > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("✓ Услуга добавлена!");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Ошибка: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadKey();
        }

        // ============================================================
        // ОТЧЕТЫ И СТАТИСТИКА
        // ============================================================

        static void ReportMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("========================================");
                Console.WriteLine("   ОТЧЕТЫ И СТАТИСТИКА");
                Console.WriteLine("========================================");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine("1. Свободные номера (v_AvailableRooms)");
                Console.WriteLine("2. Текущая загрузка (v_RoomOccupancy)");
                Console.WriteLine("3. Постоянные гости (v_LoyalGuests)");
                Console.WriteLine("4. Ежедневные доходы (v_DailyRevenue)");
                Console.WriteLine("5. Месячная статистика (v_MonthlyStats)");
                Console.WriteLine("6. История гостя (v_GuestHistory)");
                Console.WriteLine("7. Доходы по услугам (v_ServiceRevenue)");
                Console.WriteLine("0. Назад");
                Console.WriteLine();
                Console.Write("Выберите отчет: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ShowReport("v_AvailableRooms"); break;
                    case "2": ShowReport("v_RoomOccupancy"); break;
                    case "3": ShowReport("v_LoyalGuests"); break;
                    case "4": ShowReport("v_DailyRevenue"); break;
                    case "5": ShowReport("v_MonthlyStats"); break;
                    case "6": ShowGuestHistoryReport(); break;
                    case "7": ShowReport("v_ServiceRevenue"); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Неверный выбор. Нажмите Enter...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ShowReport(string viewName)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"========================================");
            Console.WriteLine($"   {viewName}");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();

            string sql = $"SELECT * FROM {viewName}";

            using var reader = DatabaseHelper.ExecuteReader(sql);

            if (!reader.HasRows)
            {
                Console.WriteLine("Нет данных для отображения.");
            }
            else
            {
                // Вывод заголовков
                Console.ForegroundColor = ConsoleColor.Yellow;
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    Console.Write($"{reader.GetName(i),-20} ");
                }
                Console.WriteLine();
                Console.WriteLine(new string('-', reader.FieldCount * 21));
                Console.ResetColor();

                // Вывод данных
                while (reader.Read())
                {
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        object value = reader.GetValue(i);
                        string display = value?.ToString() ?? "NULL";
                        if (display.Length > 19) display = display.Substring(0, 19);
                        Console.Write($"{display,-20} ");
                    }
                    Console.WriteLine();
                }
            }

            reader.Close();
            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadKey();
        }

        static void ShowGuestHistoryReport()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   ИСТОРИЯ ГОСТЯ");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();

            Console.Write("Введите ID гостя: ");
            if (!int.TryParse(Console.ReadLine(), out int guestId))
            {
                Console.WriteLine("Неверный ID");
                Console.ReadKey();
                return;
            }

            string sql = $"SELECT * FROM v_GuestHistory WHERE GuestID = {guestId}";

            using var reader = DatabaseHelper.ExecuteReader(sql);

            if (!reader.HasRows)
            {
                Console.WriteLine("У этого гостя нет бронирований.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("BookingID | BookingNumber | CheckIn    | CheckOut   | Status     | Total");
                Console.WriteLine("----------|---------------|------------|------------|------------|--------");
                Console.ResetColor();

                while (reader.Read())
                {
                    Console.WriteLine($"{reader["BookingID"],-9} | {reader["BookingNumber"],-13} | {reader["CheckInDate"],-10} | {reader["CheckOutDate"],-10} | {reader["BookingStatus"],-10} | {reader["TotalAmount"],-7:F2}");
                }
            }

            reader.Close();
            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadKey();
        }

        // ============================================================
        // ГЛОБАЛЬНЫЙ ПОИСК
        // ============================================================

        static void GlobalSearch()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   ГЛОБАЛЬНЫЙ ПОИСК");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine();

            Console.Write("Введите поисковый запрос: ");
            string query = Console.ReadLine();

            if (string.IsNullOrEmpty(query))
            {
                Console.WriteLine("Введите текст для поиска");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\nРезультаты поиска:\n");

            // Поиск гостей
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("--- ГОСТИ ---");
            Console.ResetColor();

            string guestSql = $@"
                SELECT GuestID, FirstName, LastName, Email, Phone
                FROM Guests
                WHERE IsActive = 1
                  AND (FirstName LIKE '%{query}%' OR LastName LIKE '%{query}%' 
                       OR Email LIKE '%{query}%' OR Phone LIKE '%{query}%')";

            using var reader = DatabaseHelper.ExecuteReader(guestSql);
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    Console.WriteLine($"  {reader["GuestID"]} - {reader["FirstName"]} {reader["LastName"]} ({reader["Email"]})");
                }
            }
            else
            {
                Console.WriteLine("  Гости не найдены.");
            }
            reader.Close();

            // Поиск бронирований
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n--- БРОНИРОВАНИЯ ---");
            Console.ResetColor();

            string bookingSql = $@"
                SELECT b.BookingID, b.BookingNumber, 
                       CONCAT(g.LastName, ' ', g.FirstName) AS Guest,
                       b.Status, b.TotalAmount
                FROM Bookings b
                JOIN Guests g ON b.GuestID = g.GuestID
                WHERE b.IsActive = 1
                  AND (b.BookingNumber LIKE '%{query}%' 
                       OR CONCAT(g.LastName, ' ', g.FirstName) LIKE '%{query}%')";

            using var bookingReader = DatabaseHelper.ExecuteReader(bookingSql);
            if (bookingReader.HasRows)
            {
                while (bookingReader.Read())
                {
                    Console.WriteLine($"  {bookingReader["BookingID"]} - {bookingReader["BookingNumber"]} ({bookingReader["Guest"]}) - {bookingReader["Status"]}");
                }
            }
            else
            {
                Console.WriteLine("  Бронирования не найдены.");
            }
            bookingReader.Close();

            // Поиск номеров
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n--- НОМЕРА ---");
            Console.ResetColor();

            string roomSql = $@"
                SELECT RoomID, RoomNumber, Status, PricePerNight
                FROM Rooms
                WHERE IsActive = 1
                  AND RoomNumber LIKE '%{query}%'";

            using var roomReader = DatabaseHelper.ExecuteReader(roomSql);
            if (roomReader.HasRows)
            {
                while (roomReader.Read())
                {
                    Console.WriteLine($"  {roomReader["RoomID"]} - №{roomReader["RoomNumber"]} ({roomReader["Status"]}) - {roomReader["PricePerNight"]} руб.");
                }
            }
            else
            {
                Console.WriteLine("  Номера не найдены.");
            }
            roomReader.Close();

            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadKey();
        }

        // ============================================================
        // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ
        // ============================================================

        static int GetTotalCount(string tableName)
        {
            var result = DatabaseHelper.ExecuteScalar($"SELECT COUNT(*) FROM {tableName} WHERE IsActive = 1");
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }
}