using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArchitectureLab6

{
    /// <summary>Общий тип для сотрудников и их декораторов.</summary>
    public abstract class Employee
    {
        /// <summary>Имя сотрудника.</summary>
        public abstract string Name { get; }

        /// <summary>Месячная зарплата до удержания комиссии.</summary>
        public abstract double BaseSalary { get; set; }

        /// <summary>Текущая стратегия расчёта выплаты.</summary>
        public abstract IBankService BankService { get; set; }

        /// <summary>Возвращает должность и добавленные характеристики.</summary>
        public abstract string GetInfo();

        /// <summary>Рассчитывает выплату через текущий банк.</summary>
        public double CalculateSalary()
        {
            // Читаем текущие свойства, даже если вызов сделан через декоратор.
            return BankService.CalculateSalary(BaseSalary);
        }
    }

    /// <summary>Хранит состояние обычного сотрудника с должностью.</summary>
    public abstract class EmployeeWithPosition : Employee
    {
        private readonly string _name; // Имя задаётся при создании.
        private double _baseSalary;     // Единственное поле с зарплатой.
        private IBankService _bankService; // Единственное поле со стратегией.

        /// <summary>Создаёт сотрудника с именем, зарплатой и выбранным банком.</summary>
        protected EmployeeWithPosition(string name, double salary, IBankService bankService)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Введите имя сотрудника.", nameof(name));
            }

            _name = name.Trim();       // Убираем пробелы по краям имени.
            BaseSalary = salary;       // Проверяем зарплату через сеттер.
            BankService = bankService; // Проверяем стратегию через сеттер.
        }

        /// <inheritdoc />
        public sealed override string Name { get { return _name; } }

        /// <inheritdoc />
        public sealed override double BaseSalary
        {
            get { return _baseSalary; }
            set
            {
                SalaryValidation.Check(value); // Не даём испортить состояние после создания.
                _baseSalary = value;
            }
        }

        /// <inheritdoc />
        public sealed override IBankService BankService
        {
            get { return _bankService; }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(value));
                }

                _bankService = value; // Смена банка не требует создавать сотрудника заново.
            }
        }
    }

    /// <summary>Сотрудник с должностью инженера.</summary>
    public sealed class Engineer : EmployeeWithPosition
    {
        /// <summary>Создаёт инженера.</summary>
        public Engineer(string name, double salary, IBankService bankService)
            : base(name, salary, bankService) // Общую инициализацию выполняет базовый класс.
        {
        }

        /// <inheritdoc />
        public override string GetInfo() { return "Инженер"; }
    }

    /// <summary>Сотрудник с должностью менеджера.</summary>
    public sealed class Manager : EmployeeWithPosition
    {
        /// <summary>Создаёт менеджера.</summary>
        public Manager(string name, double salary, IBankService bankService)
            : base(name, salary, bankService)
        {
        }

        /// <inheritdoc />
        public override string GetInfo() { return "Менеджер"; }
    }

    /// <summary>Сотрудник с должностью научного сотрудника.</summary>
    public sealed class Scientist : EmployeeWithPosition
    {
        /// <summary>Создаёт научного сотрудника.</summary>
        public Scientist(string name, double salary, IBankService bankService)
            : base(name, salary, bankService)
        {
        }

        /// <inheritdoc />
        public override string GetInfo() { return "Научный сотрудник"; }
    }
}