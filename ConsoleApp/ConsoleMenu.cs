using System;
using System.Globalization;
using EmployeeLab6.Application;
using EmployeeLab6.Domain;
namespace EmployeeLab6.ConsoleApp {
    // Меню переводит ввод в вызовы каталога; комиссии здесь не вычисляются.
    /// <summary>
    /// Читает команды и данные из консоли, передаёт операции каталогу и выводит результат.
    /// </summary>
    internal sealed class ConsoleMenu {
        private readonly EmployeeCatalog _catalog;
        /// <summary>
        /// Подключает каталог, с которым будет работать меню.
        /// </summary>
        /// <param name="catalog">Созданный точкой сборки каталог сотрудников.</param>
        internal ConsoleMenu(EmployeeCatalog catalog) { _catalog = catalog; }
        /// <summary>
        /// Показывает меню и обрабатывает команды до выбора выхода или завершения ввода.
        /// </summary>
        internal void Run() {
            while (true) {
                Console.WriteLine("\n1 — Добавить; 2 — Английский; 3 — Степень; 4 — Банк; 5 — Список; 0 — Выход");
                string command = Ask("Команда: ");
                if (command == null || command == "0") return; // EOF тоже завершает меню.
                switch (command) {
                    case "1": Add(); break;
                    case "2": English(); break;
                    case "3": Degree(); break;
                    case "4": ChangeBank(); break;
                    case "5": Show(); break;
                    default: Console.WriteLine("Неизвестная команда."); break;
                }
            }
        }
        /// <summary>
        /// Читает данные нового сотрудника, создаёт экземпляр выбранной должности и передаёт его каталогу.
        /// </summary>
        /// <remarks>При неверном вводе или отсутствии выбранного банка каталог не изменяется.</remarks>
        private void Add() {
            string name = Ask("Имя: ");
            if (string.IsNullOrWhiteSpace(name)) { Console.WriteLine("Введите имя."); return; }
            string role = Ask("Должность: 1 — инженер, 2 — менеджер, 3 — научный сотрудник: ");
            if (role != "1" && role != "2" && role != "3") { Console.WriteLine("Нет такой должности."); return; }
            string input = Ask("Зарплата: ");
            double salary;
            // Используем десятичный разделитель текущей культуры.
            if (!double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out salary)
                || !SalaryValidation.IsValid(salary)) { Console.WriteLine("Введите конечную неотрицательную сумму."); return; }
            IBankService bank = ChooseBank();
            if (bank == null) return;
            // Общий тип позволяет передать сотрудника любой должности в каталог.
            Employee employee;
            switch (role) {
                case "1": employee = new Engineer(name, salary, bank); break;
                case "2": employee = new Manager(name, salary, bank); break;
                default: employee = new Scientist(name, salary, bank); break;
            }
            _catalog.Add(employee);
            Console.WriteLine("Сотрудник добавлен.");
        }
        /// <summary>
        /// Читает необязательные сведения о сертификате и добавляет английский выбранному сотруднику.
        /// </summary>
        /// <remarks>Пустые поля допустимы; неверная дата отменяет добавление.</remarks>
        private void English() {
            int index;
            if (!TryChoose(out index)) return;
            string title = Ask("Название сертификата (Enter — пропустить): ");
            if (title == null) return;
            string text = Ask("Дата дд.мм.гггг (Enter — пропустить): ");
            if (text == null) return;
            DateTime? date = null;
            if (text.Length != 0) {
                DateTime parsed;
                if (!DateTime.TryParseExact(text, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out parsed) || parsed > DateTime.Today) {
                    Console.WriteLine("Введите существующую дату не позднее сегодняшней."); return;
                }
                date = parsed;
            }
            _catalog.AddEnglish(index, title, date);
            Console.WriteLine("Английский добавлен.");
        }
        /// <summary>
        /// Читает необязательные сведения о защите и добавляет степень выбранному сотруднику.
        /// </summary>
        /// <remarks>Пустые поля допустимы; неверный год отменяет добавление.</remarks>
        private void Degree() {
            int index;
            if (!TryChoose(out index)) return;
            string area = Ask("Область науки (Enter — пропустить): ");
            if (area == null) return;
            string title = Ask("Тема (Enter — пропустить): ");
            if (title == null) return;
            string text = Ask("Год защиты (Enter — пропустить): ");
            if (text == null) return;
            int? year = null;
            if (text.Length != 0) {
                int parsed;
                if (!int.TryParse(text, out parsed) || parsed < 1 || parsed > DateTime.Today.Year) {
                    Console.WriteLine("Недопустимый год защиты."); return;
                }
                year = parsed;
            }
            _catalog.AddDegree(index, area, title, year);
            Console.WriteLine("Степень добавлена.");
        }
        /// <summary>
        /// Выбирает сотрудника и банк, затем выводит выплату по новой стратегии.
        /// </summary>
        private void ChangeBank() {
            int index;
            if (!TryChoose(out index)) return;
            IBankService bank = ChooseBank();
            if (bank == null) return;
            _catalog.ChangeBank(index, bank);
            Console.WriteLine("Новая выплата: " + _catalog.Read(index).Payment.ToString("F2"));
        }
        /// <summary>
        /// Преобразует пункт консольного меню в банковскую стратегию.
        /// </summary>
        /// <returns>Стратегия выбранного банка либо null при неправильном выборе или конце ввода.</returns>
        private static IBankService ChooseBank() {
            string choice = Ask("Банк: 1 — Сбербанк, 2 — Газпромбанк: ");
            if (choice == "1") return new Sberbank();
            if (choice == "2") return new Gazprombank();
            if (choice != null) Console.WriteLine("Нет такого банка.");
            return null;
        }
        /// <summary>
        /// Показывает список и преобразует номер записи в индекс каталога.
        /// </summary>
        /// <param name="index">Индекс с нуля при успешном выборе; иначе минус один.</param>
        /// <returns>Истина, если выбран существующий сотрудник; иначе ложь.</returns>
        private bool TryChoose(out int index) {
            index = -1;
            Show();
            if (_catalog.Count == 0) return false;
            int number;
            if (!int.TryParse(Ask("Номер сотрудника: "), out number) || number < 1 || number > _catalog.Count) {
                Console.WriteLine("Нет сотрудника с таким номером."); return false;
            }
            index = number - 1; // В меню нумерация с 1, в списке с 0.
            return true;
        }
        /// <summary>
        /// Выводит снимки записей с должностью, характеристиками, банком и выплатой.
        /// </summary>
        private void Show() {
            if (_catalog.Count == 0) { Console.WriteLine("Список пуст."); return; }
            for (int i = 0; i < _catalog.Count; i++) {
                EmployeeRow row = _catalog.Read(i);
                Console.WriteLine((i + 1) + ". " + row.Name + " — " + row.Info);
                // F2 форматирует текст, но не округляет значение в модели.
                Console.WriteLine("   " + row.Bank + "; зарплата: " + row.Salary.ToString("F2")
                    + "; к выплате: " + row.Payment.ToString("F2"));
            }
        }
        /// <summary>
        /// Показывает приглашение и читает одну строку из консоли.
        /// </summary>
        /// <param name="prompt">Текст приглашения перед вводом.</param>
        /// <returns>Строка без крайних пробелов, пустая строка при нажатии Enter либо null при конце потока.</returns>
        private static string Ask(string prompt) {
            Console.Write(prompt);
            return Console.ReadLine()?.Trim(); // null — конец потока, пустая строка — Enter.
        }
    }
}
