using System;
namespace EmployeeLab6.Domain {
    /// <summary>
    /// Хранит данные сотрудника, выбирает текущую стратегию выплаты и делегирует построение описания отдельному компоненту.
    /// </summary>
    public abstract class Employee {
        private IEmployeeInfo _info; // Здесь меняется только цепочка описания.
        private double _baseSalary;
        private IBankService _bankService;

        /// <summary>
        /// Создаёт сотрудника с должностью, допустимой зарплатой и начальной банковской стратегией.
        /// </summary>
        /// <param name="name">Непустое имя сотрудника; пробелы по краям удаляются.</param>
        /// <param name="salary">Конечная неотрицательная месячная зарплата до комиссии.</param>
        /// <param name="bank">Начальная банковская стратегия.</param>
        /// <param name="position">Непустое название должности для начального описания.</param>
        /// <exception cref="System.ArgumentException">Имя или название должности отсутствуют либо состоят только из пробельных символов.</exception>
        /// <exception cref="System.ArgumentOutOfRangeException">Зарплата отрицательная, бесконечная или равна NaN.</exception>
        /// <exception cref="System.ArgumentNullException">Банковская стратегия не передана.</exception>
        protected Employee(string name, double salary, IBankService bank, string position) {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Введите имя.", nameof(name));
            Name = name.Trim();
            BaseSalary = salary; // Используем ту же проверку, что и при изменении.
            BankService = bank;
            _info = new PositionInfo(position);
        }

        /// <summary>
        /// Получает имя, заданное при создании сотрудника.
        /// </summary>
        /// <value>Имя без начальных и конечных пробелов.</value>
        public string Name { get; }
        /// <summary>
        /// Получает или задаёт месячную зарплату до удержания комиссии.
        /// </summary>
        /// <value>Конечная неотрицательная сумма; ноль допустим.</value>
        /// <exception cref="System.ArgumentOutOfRangeException">При записи задана отрицательная или неконечная сумма.</exception>
        public double BaseSalary {
            get { return _baseSalary; }
            set { SalaryValidation.Check(value); _baseSalary = value; }
        }
        /// <summary>
        /// Получает или заменяет банковскую стратегию без пересоздания сотрудника.
        /// </summary>
        /// <value>Текущая ненулевая стратегия расчёта выплаты.</value>
        /// <exception cref="System.ArgumentNullException">При записи передано null.</exception>
        public IBankService BankService {
            get { return _bankService; }
            set { _bankService = value ?? throw new ArgumentNullException(nameof(value)); }
        }
        /// <summary>
        /// Получает описание из текущей цепочки компонентов.
        /// </summary>
        /// <returns>Название должности с добавленными характеристиками либо только название должности.</returns>
        public string GetInfo() => _info.GetInfo();
        /// <summary>
        /// Передаёт текущую базовую зарплату текущей банковской стратегии.
        /// </summary>
        /// <returns>Сумма к перечислению, вычисленная выбранной стратегией.</returns>
        public double CalculateSalary() => BankService.CalculateSalary(BaseSalary);
        /// <summary>
        /// Дополняет текущее описание, не заменяя сотрудника и не изменяя его зарплату или банк.
        /// </summary>
        /// <param name="decorate">Функция, получающая прежнее описание и возвращающая декоратор над ним.</param>
        /// <exception cref="System.ArgumentNullException">Функция не передана.</exception>
        /// <exception cref="System.InvalidOperationException">Функция вернула null вместо декоратора.</exception>
        /// <remarks>Если создание декоратора завершается исключением, прежнее описание не заменяется.</remarks>
        public void AddInfo(Func<IEmployeeInfo, EmployeeDecorator> decorate) {
            if (decorate == null) throw new ArgumentNullException(nameof(decorate));
            // Конструктор сначала проверяет сведения; при ошибке старое описание сохраняется.
            _info = decorate(_info) ?? throw new InvalidOperationException("Не создан декоратор.");
        }
    }
}
