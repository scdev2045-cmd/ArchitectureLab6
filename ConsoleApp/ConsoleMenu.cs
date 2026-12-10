using System;
using System.Collections.Generic;
using System.Globalization;
using EmployeeLab6.Application;

namespace EmployeeLab6.ConsoleApp
{
    internal class ConsoleMenu
    {
        private readonly IEmployeeCatalog _catalog;

        internal ConsoleMenu(IEmployeeCatalog catalog)
        {
            if (catalog == null)
            {
                throw new ArgumentNullException(nameof(catalog));
            }

            _catalog = catalog;
        }

        internal void Run()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1 - Добавить сотрудника");
                Console.WriteLine("2 - Добавить английский Intermediate");
                Console.WriteLine("3 - Добавить учёную степень");
                Console.WriteLine("4 - Сменить банк");
                Console.WriteLine("5 - Показать сотрудников и выплаты");
                Console.WriteLine("0 - Выход");

                string command = Ask("Команда: ");
                if (command == null || command == "0")
                {
                    return;
                }

                switch (command)
                {
                    case "1":
                        AddEmployee();
                        break;
                    case "2":
                        AddEnglish();
                        break;
                    case "3":
                        AddDegree();
                        break;
                    case "4":
                        ChangeBank();
                        break;
                    case "5":
                        ShowEmployees();
                        break;
                    default:
                        Console.WriteLine("Выберите пункт меню от 0 до 5.");
                        break;
                }
            }
        }

        private void AddEmployee()
        {
            string name = Ask("Имя: ");
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Имя не может быть пустым.");
                return;
            }

            int positionIndex = ChooseFromList("Должность:", _catalog.GetPositionNames());
            if (positionIndex == -1)
            {
                return;
            }

            string salaryInput = Ask("Месячная зарплата: ");
            if (string.IsNullOrWhiteSpace(salaryInput))
            {
                Console.WriteLine("Зарплата не введена.");
                return;
            }

            // Приводим запятую к точке, чтобы принимались оба формата дробных чисел.
            string normalizedSalary = salaryInput.Replace(',', '.');
            double salary;
            bool isParsed = double.TryParse(
                normalizedSalary,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out salary);

            if (!isParsed || !_catalog.IsSalaryValid(salary))
            {
                Console.WriteLine("Введите конечное неотрицательное число.");
                return;
            }

            int bankIndex = ChooseFromList("Банк:", _catalog.GetBankNames());
            if (bankIndex == -1)
            {
                return;
            }

            _catalog.AddEmployee(name, positionIndex, salary, bankIndex);
            Console.WriteLine("Сотрудник добавлен.");
        }

        private void AddEnglish()
        {
            int index;
            if (!TryChooseEmployee(out index))
            {
                return;
            }

            if (_catalog.HasEnglish(index))
            {
                Console.WriteLine("У этого сотрудника уже добавлен английский уровня Intermediate.");
                return;
            }

            string title = Ask("Название сертификата (Enter - пропустить): ");
            if (title == null)
            {
                return;
            }

            string dateText = Ask("Дата дд.мм.гггг (Enter - пропустить): ");
            if (dateText == null)
            {
                return;
            }

            DateTime? date = null;
            if (dateText.Length > 0)
            {
                DateTime parsedDate;
                bool isValidDate = DateTime.TryParseExact(
                    dateText,
                    "dd.MM.yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out parsedDate);

                if (!isValidDate || parsedDate > DateTime.Today)
                {
                    Console.WriteLine("Введите существующую дату не позднее сегодняшнего дня.");
                    return;
                }

                date = parsedDate;
            }

            _catalog.AddEnglish(index, title, date);
            Console.WriteLine("Характеристика добавлена.");
        }

        private void AddDegree()
        {
            int index;
            if (!TryChooseEmployee(out index))
            {
                return;
            }

            string area = Ask("Область науки (Enter - пропустить): ");
            if (area == null)
            {
                return;
            }

            string title = Ask("Тема диссертации (Enter - пропустить): ");
            if (title == null)
            {
                return;
            }

            string yearText = Ask("Год защиты (Enter - пропустить): ");
            if (yearText == null)
            {
                return;
            }

            int? year = null;
            if (yearText.Length > 0)
            {
                int parsedYear;
                bool isValidYear = int.TryParse(yearText, out parsedYear);

                if (!isValidYear || parsedYear < 1 || parsedYear > DateTime.Today.Year)
                {
                    Console.WriteLine("Некорректный год защиты.");
                    return;
                }

                year = parsedYear;
            }

            _catalog.AddDegree(index, area, title, year);
            Console.WriteLine("Характеристика добавлена.");
        }

        private void ChangeBank()
        {
            int index;
            if (!TryChooseEmployee(out index))
            {
                return;
            }

            int bankIndex = ChooseFromList("Новый банк:", _catalog.GetBankNames());
            if (bankIndex == -1)
            {
                return;
            }

            _catalog.ChangeBank(index, bankIndex);
            EmployeeRow updated = _catalog.Read(index);
            Console.WriteLine("Банк изменён. Новая выплата: " + updated.Payment.ToString("F2"));
        }

        private int ChooseFromList(string title, List<string> items)
        {
            Console.WriteLine(title);
            for (int i = 0; i < items.Count; i++)
            {
                Console.WriteLine((i + 1) + " - " + items[i]);
            }

            string input = Ask("Выбор: ");
            int number;
            if (!int.TryParse(input, out number) || number < 1 || number > items.Count)
            {
                Console.WriteLine("Неверный номер пункта.");
                return -1;
            }

            return number - 1;
        }

        private bool TryChooseEmployee(out int index)
        {
            index = -1;

            if (_catalog.Count == 0)
            {
                Console.WriteLine("Список сотрудников пуст. Сначала добавьте сотрудника.");
                return false;
            }

            ShowEmployees();

            string input = Ask("Номер сотрудника: ");
            int number;
            if (!int.TryParse(input, out number) || number < 1 || number > _catalog.Count)
            {
                Console.WriteLine("Нет сотрудника с таким номером.");
                return false;
            }

            index = number - 1;
            return true;
        }

        private void ShowEmployees()
        {
            if (_catalog.Count == 0)
            {
                Console.WriteLine("Список сотрудников пуст.");
                return;
            }

            for (int i = 0; i < _catalog.Count; i++)
            {
                EmployeeRow row = _catalog.Read(i);
                Console.WriteLine((i + 1) + ". " + row.Name + " - " + row.Info);
                Console.WriteLine(
                    "   Банк: " + row.Bank +
                    "; зарплата: " + row.Salary.ToString("F2") +
                    "; к выплате: " + row.Payment.ToString("F2"));
            }
        }

        private static string Ask(string prompt)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (input == null)
            {
                return null;
            }

            return input.Trim();
        }
    }
}