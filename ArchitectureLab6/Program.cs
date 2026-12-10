using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArchitectureLab6

{
    internal static class Program
    {
        private static void Main()
        {
            var employees = new List<Employee>(); // Данные живут до закрытия программы.

            while (true) // После каждой операции снова показываем меню.
            {
                Console.WriteLine();
                Console.WriteLine("1 — Добавить сотрудника");
                Console.WriteLine("2 — Добавить английский Intermediate");
                Console.WriteLine("3 — Добавить учёную степень");
                Console.WriteLine("4 — Сменить банк");
                Console.WriteLine("5 — Показать сотрудников и выплаты");
                Console.WriteLine("0 — Выход");
                Console.Write("Команда: ");

                string command = Console.ReadLine();
                if (command == null || command.Trim() == "0")
                {
                    return; // Выходим также при закрытии потока ввода.
                }

                switch (command.Trim())
                {
                    case "1":
                        AddEmployee(employees);
                        break;
                    case "2":
                        AddEnglish(employees);
                        break;
                    case "3":
                        AddDegree(employees);
                        break;
                    case "4":
                        ChangeBank(employees);
                        break;
                    case "5":
                        ShowEmployees(employees);
                        break;
                    default:
                        Console.WriteLine("Выберите пункт от 0 до 5.");
                        break;
                }
            }
        }

        private static void AddEmployee(List<Employee> employees)
        {
            string name = ReadText("Имя: ");
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Имя не может быть пустым.");
                return;
            }

            Console.WriteLine("1 — Инженер, 2 — Менеджер, 3 — Научный сотрудник");
            string position = ReadText("Должность: ");
            if (position != "1" && position != "2" && position != "3")
            {
                Console.WriteLine("Нет такой должности.");
                return;
            }

            string salaryText = ReadText("Месячная зарплата: ");
            double salary;

            // Разделитель дробной части берётся из настроек системы.
            if (!double.TryParse(salaryText, NumberStyles.Float,
                    CultureInfo.CurrentCulture, out salary) || !SalaryValidation.IsValid(salary))
            {
                Console.WriteLine("Введите конечное неотрицательное число.");
                return;
            }

            IBankService bank = ChooseBank();
            if (bank == null)
            {
                return; // При неверном выборе сотрудника не добавляем.
            }

            Employee employee; // Все должности храним под общим типом.
            switch (position)
            {
                case "1":
                    employee = new Engineer(name, salary, bank);
                    break;
                case "2":
                    employee = new Manager(name, salary, bank);
                    break;
                default:
                    employee = new Scientist(name, salary, bank);
                    break;
            }

            employees.Add(employee);
            Console.WriteLine("Сотрудник добавлен.");
        }

        private static void AddEnglish(List<Employee> employees)
        {
            int index;
            if (!TryChooseEmployee(employees, out index))
            {
                return;
            }

            string title = ReadText("Название сертификата (Enter — пропустить): ");
            string text = ReadText("Дата дд.мм.гггг (Enter — пропустить): ");
            DateTime? date = null; // Без даты характеристику тоже можно добавить.

            if (text.Length != 0)
            {
                DateTime parsedDate;
                if (!DateTime.TryParseExact(text, "dd.MM.yyyy",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate)
                    || parsedDate > DateTime.Today)
                {
                    Console.WriteLine("Введите существующую дату не позднее сегодняшней.");
                    return;
                }

                date = parsedDate;
            }

            // Меняем внешнюю оболочку, но сохраняем того же сотрудника внутри.
            employees[index] = new IntermediateEnglishCertificate(employees[index], title, date);
            Console.WriteLine("Характеристика добавлена.");
        }

        private static void AddDegree(List<Employee> employees)
        {
            int index;
            if (!TryChooseEmployee(employees, out index))
            {
                return;
            }

            string area = ReadText("Область науки (Enter — пропустить): ");
            string title = ReadText("Тема диссертации (Enter — пропустить): ");
            string text = ReadText("Год защиты (Enter — пропустить): ");
            int? year = null; // Без года характеристику тоже можно добавить.

            if (text.Length != 0)
            {
                int parsedYear;
                if (!int.TryParse(text, out parsedYear) ||
                    parsedYear < 1 || parsedYear > DateTime.Today.Year)
                {
                    Console.WriteLine("Некорректный год защиты.");
                    return;
                }

                year = parsedYear;
            }

            // Оборачиваем текущее значение, чтобы не потерять прежние характеристики.
            employees[index] = new AcademicDegree(employees[index], area, title, year);
            Console.WriteLine("Характеристика добавлена.");
        }

        private static void ChangeBank(List<Employee> employees)
        {
            int index;
            if (!TryChooseEmployee(employees, out index))
            {
                return;
            }

            IBankService bank = ChooseBank();
            if (bank == null)
            {
                return;
            }

            // Сеттер пройдёт через декораторы до исходного сотрудника.
            employees[index].BankService = bank;
            Console.WriteLine("Банк изменён. Выплата: " +
                              employees[index].CalculateSalary().ToString("F2"));
        }

        private static IBankService ChooseBank()
        {
            Console.WriteLine("1 — Сбербанк, 2 — Газпромбанк");
            string choice = ReadText("Банк: ");

            if (choice == "1")
            {
                return new Sberbank();
            }

            if (choice == "2")
            {
                return new Gazprombank();
            }

            Console.WriteLine("Нет такого банка.");
            return null; // Операция отменяется, стратегия не меняется.
        }

        private static bool TryChooseEmployee(List<Employee> employees, out int index)
        {
            index = -1; // Начальное значение обозначает отсутствие выбора.

            if (employees.Count == 0)
            {
                Console.WriteLine("Сначала добавьте сотрудника.");
                return false;
            }

            ShowEmployees(employees);
            int number;
            string text = ReadText("Номер сотрудника: ");

            if (!int.TryParse(text, out number) || number < 1 || number > employees.Count)
            {
                Console.WriteLine("Нет сотрудника с таким номером.");
                return false;
            }

            index = number - 1; // Номера на экране с единицы, индексы списка с нуля.
            return true;
        }

        private static void ShowEmployees(List<Employee> employees)
        {
            if (employees.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }

            for (int i = 0; i < employees.Count; i++)
            {
                Employee employee = employees[i]; // Может быть сотрудником или декоратором.
                Console.WriteLine((i + 1) + ". " + employee.Name + " — " + employee.GetInfo());
                Console.WriteLine("   Банк: " + employee.BankService.Name +
                    "; зарплата: " + employee.BaseSalary.ToString("F2") +
                    "; к выплате: " + employee.CalculateSalary().ToString("F2"));
            }
        }

        private static string ReadText(string prompt)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            return input == null ? "" : input.Trim(); // Приводим пустой ввод к одной форме.
        }
    }
}