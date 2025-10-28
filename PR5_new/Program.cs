
using System;
using System.Linq;

namespace PR5
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== СИСТЕМА ДОБАВЛЕНИЯ ПОЛЬЗОВАТЕЛЕЙ ===");
                Console.WriteLine("1. Добавить сотрудника");
                Console.WriteLine("2. Добавить клиента");
                Console.WriteLine("3. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddEmployee();
                        break;
                    case "2":
                        AddClient();
                        break;
                    case "3":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        static void AddEmployee()
        {
            Console.Clear();
            var helper = new Helper();

            Console.Write("Введите имя сотрудника: ");
            string firstName = Console.ReadLine();
            Console.Write("Введите фамилию сотрудника: ");
            string lastName = Console.ReadLine();
            Console.Write("Введите ID должности (1-админ, 2-менеджер, 3-водитель, 4-диспетчер): ");
            int positionId = int.TryParse(Console.ReadLine(), out int posId) ? posId : 3;
            Console.Write("Введите телефон: ");
            string phone = Console.ReadLine();
            Console.Write("Введите email: ");
            string email = Console.ReadLine();
            Console.Write("Введите дату приема на работу (гггг-мм-дд): ");
            DateTime? hireDate = DateTime.TryParse(Console.ReadLine(), out DateTime date) ? date : DateTime.Today;

            try
            {
                int employeeId = helper.CreateEmployee(firstName, lastName, phone, email, positionId, hireDate);

                Console.Write("Введите пароль для учетной записи: ");
                string password = Console.ReadLine();

                helper.CreateUser(email, password, employeeId: employeeId);
                Console.WriteLine("Учетная запись пользователя создана!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void AddClient()
        {
            Console.Clear();

            var helper = new Helper();
            Console.Write("Введите название компании: ");
            string companyName = Console.ReadLine();
            Console.Write("Введите контактное лицо: ");
            string contactPerson = Console.ReadLine();
            Console.Write("Введите телефон: ");
            string phone = Console.ReadLine();
            Console.Write("Введите email: ");
            string email = Console.ReadLine();
            Console.Write("Введите адрес: ");
            string address = Console.ReadLine();

            try
            {
                int clientId = helper.CreateClient(companyName, contactPerson, phone, email, address);

                Console.Write("Введите пароль для учетной записи клиента: ");
                string password = Console.ReadLine();

                helper.CreateUser(email, password, clientId: clientId);
                Console.WriteLine("Учетная запись пользователя создана!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}