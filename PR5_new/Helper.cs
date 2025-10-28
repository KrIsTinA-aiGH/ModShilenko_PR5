
using HashPasswords;
using System;
using System.Linq;
using PR5_new.Models;

namespace PR5
{
    public class Helper
    {
        private static AutobaseEntities _context;

        public static AutobaseEntities GetContext()
        {
            if (_context == null)
            {
                _context = new AutobaseEntities();
            }
            return _context;
        }

        public void CreateUser(string email, string password, int? employeeId = null, int? clientId = null)
        {
            var context = GetContext();
            var user = new Users
            {
                EmployeeID = employeeId,
                ClientID = clientId,
                Email = email,
                Password = password,
                PasswordHash = HashPassword.HashPasswordMethod(password)
            };

            context.Users.Add(user);
            context.SaveChanges();
            Console.WriteLine($"Пользователь {email} успешно создан!");
        }

        public int CreateClient(string companyName, string contactPerson, string phone, string email, string address = null)
        {
            var context = GetContext();
            var client = new Clients
            {
                ClientID = context.Clients.Any() ? context.Clients.Max(x => x.ClientID) + 1 : 1,
                CompanyName = companyName,
                ContactPerson = contactPerson,
                Phone = phone,
                Email = email,
                Address = address
            };

            context.Clients.Add(client);
            context.SaveChanges();
            Console.WriteLine($"Клиент {companyName} ({contactPerson}) успешно создан!");

            return client.ClientID;
        }

        
        public int CreateEmployee(string firstName, string lastName, string phone, string email,
                                int positionId, DateTime? hireDate = null)
        {
            var context = GetContext(); 
            var employee = new Employees
            {
                EmployeeID = context.Employees.Any() ? context.Employees.Max(x => x.EmployeeID) + 1 : 1,
                FirstName = firstName,
                LastName = lastName,
                Phone = phone,
                Email = email,
                PositionID = positionId,
                HireDate = hireDate ?? DateTime.Today
            };

            context.Employees.Add(employee);
            context.SaveChanges();
            Console.WriteLine($"Сотрудник {firstName} {lastName} успешно создан!");

            return employee.EmployeeID;
        }
    }
}