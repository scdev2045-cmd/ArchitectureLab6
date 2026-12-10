using System;
using System.Collections.Generic;
using EmployeeLab6.Domain;

namespace EmployeeLab6.Application
{
    /// <summary>
    /// Управляет коллекцией сотрудников в памяти и выполняет операции над ними.
    /// </summary>
    public class EmployeeCatalog : IEmployeeCatalog
    {
        private readonly List<Employee> _employees = new List<Employee>();
        private readonly List<IBankService> _banks = new List<IBankService>();
        private readonly List<IEmployeeFactory> _positionFactories = new List<IEmployeeFactory>();

        /// <summary>
        /// Инициализирует каталог заданными наборами банковских сервисов и фабрик должностей.
        /// </summary>
        /// <param name="banks">Начальный список доступных банковских стратегий.</param>
        /// <param name="positionFactories">Начальный список фабрик для создания должностей.</param>
        /// <exception cref="System.ArgumentNullException">
        /// Выбрасывается, если один из списков или его элемент равен <c>null</c>.
        /// </exception>
        public EmployeeCatalog(List<IBankService> banks, List<IEmployeeFactory> positionFactories)
        {
            if (banks == null)
            {
                throw new ArgumentNullException(nameof(banks));
            }

            if (positionFactories == null)
            {
                throw new ArgumentNullException(nameof(positionFactories));
            }

            for (int i = 0; i < banks.Count; i++)
            {
                RegisterBank(banks[i]);
            }

            for (int i = 0; i < positionFactories.Count; i++)
            {
                RegisterPosition(positionFactories[i]);
            }
        }

        /// <summary>
        /// Получает текущее количество сотрудников в каталоге.
        /// </summary>
        /// <value>Число сохранённых записей.</value>
        public int Count
        {
            get { return _employees.Count; }
        }

        /// <summary>
        /// Регистрирует дополнительный банковский сервис без изменения кода каталога.
        /// </summary>
        /// <param name="bank">Реализация интерфейса <see cref="IBankService"/>.</param>
        /// <exception cref="System.ArgumentNullException">
        /// Выбрасывается, если параметр <paramref name="bank"/> равен <c>null</c>.
        /// </exception>
        public virtual void RegisterBank(IBankService bank)
        {
            if (bank == null)
            {
                throw new ArgumentNullException(nameof(bank));
            }

            _banks.Add(bank);
        }

        /// <summary>
        /// Регистрирует дополнительную фабрику должности без изменения кода каталога.
        /// </summary>
        /// <param name="factory">Реализация интерфейса <see cref="IEmployeeFactory"/>.</param>
        /// <exception cref="System.ArgumentNullException">
        /// Выбрасывается, если параметр <paramref name="factory"/> равен <c>null</c>.
        /// </exception>
        public virtual void RegisterPosition(IEmployeeFactory factory)
        {
            if (factory == null)
            {
                throw new ArgumentNullException(nameof(factory));
            }

            _positionFactories.Add(factory);
        }

        /// <summary>
        /// Возвращает список названий всех зарегистрированных должностей.
        /// </summary>
        /// <returns>Новый список названий должностей.</returns>
        public virtual List<string> GetPositionNames()
        {
            List<string> names = new List<string>();
            for (int i = 0; i < _positionFactories.Count; i++)
            {
                names.Add(_positionFactories[i].PositionName);
            }

            return names;
        }

        /// <summary>
        /// Возвращает список названий всех зарегистрированных банковских сервисов.
        /// </summary>
        /// <returns>Новый список названий банков.</returns>
        public virtual List<string> GetBankNames()
        {
            List<string> names = new List<string>();
            for (int i = 0; i < _banks.Count; i++)
            {
                names.Add(_banks[i].Name);
            }

            return names;
        }

        /// <summary>
        /// Проверяет допустимость суммы базовой зарплаты по правилам доменной модели.
        /// </summary>
        /// <param name="salary">Проверяемая сумма зарплаты.</param>
        /// <returns>
        /// Возвращает <c>true</c>, если зарплата конечна и не отрицательна; иначе — <c>false</c>.
        /// </returns>
        public virtual bool IsSalaryValid(double salary)
        {
            return SalaryValidation.IsValid(salary);
        }

        /// <summary>
        /// Создаёт сотрудника выбранной должности и добавляет его в каталог.
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="positionIndex">Индекс должности с нуля.</param>
        /// <param name="salary">Базовая месячная зарплата.</param>
        /// <param name="bankIndex">Индекс банковского сервиса с нуля.</param>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Выбрасывается, если индекс должности, индекс банка или сумма зарплаты некорректны.
        /// </exception>
        /// <exception cref="System.ArgumentException">
        /// Выбрасывается, если имя сотрудника пустое.
        /// </exception>
        public virtual void AddEmployee(string name, int positionIndex, double salary, int bankIndex)
        {
            if (positionIndex < 0 || positionIndex >= _positionFactories.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(positionIndex), "Выбрана несуществующая должность.");
            }

            if (bankIndex < 0 || bankIndex >= _banks.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(bankIndex), "Выбран несуществующий банк.");
            }

            IEmployeeFactory factory = _positionFactories[positionIndex];
            IBankService bank = _banks[bankIndex];
            Employee employee = factory.Create(name, salary, bank);
            _employees.Add(employee);
        }

        /// <summary>
        /// Формирует снимок данных выбранного сотрудника для передачи в интерфейс.
        /// </summary>
        /// <param name="index">Индекс сотрудника в каталоге (с нуля).</param>
        /// <returns>DTO-объект с именем, описанием, банком, зарплатой и рассчитанной выплатой.</returns>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Выбрасывается, если индекс выходит за пределы списка сотрудников.
        /// </exception>
        public virtual EmployeeRow Read(int index)
        {
            Employee employee = GetEmployee(index);
            return new EmployeeRow(
                employee.Name,
                employee.GetInfo(),
                employee.BankService.Name,
                employee.BaseSalary,
                employee.CalculateSalary());
        }

        /// <summary>
        /// Проверяет, добавлено ли сотруднику знание английского языка уровня Intermediate.
        /// </summary>
        /// <param name="index">Индекс сотрудника в каталоге (с нуля).</param>
        /// <returns>
        /// Возвращает <c>true</c>, если характеристика уже присутствует; иначе — <c>false</c>.
        /// </returns>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Выбрасывается, если индекс выходит за пределы списка сотрудников.
        /// </exception>
        public virtual bool HasEnglish(int index)
        {
            Employee employee = GetEmployee(index);
            return employee.HasFeature(IntermediateEnglishCertificate.FeatureKeyName);
        }

        /// <summary>
        /// Добавляет существующему сотруднику характеристику знания английского языка уровня Intermediate.
        /// </summary>
        /// <param name="index">Индекс сотрудника в каталоге (с нуля).</param>
        /// <param name="title">Необязательное наименование сертификата.</param>
        /// <param name="date">Необязательная дата сертификата.</param>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Выбрасывается, если индекс вне списка или дата сертификата указана в будущем.
        /// </exception>
        /// <exception cref="System.InvalidOperationException">
        /// Выбрасывается, если знание английского уже добавлено данному сотруднику.
        /// </exception>
        public virtual void AddEnglish(int index, string title, DateTime? date)
        {
            Employee employee = GetEmployee(index);
            EmployeeDecorator decorator = new IntermediateEnglishCertificate(employee.Info, title, date);
            employee.ApplyDecorator(decorator);
        }

        /// <summary>
        /// Добавляет существующему сотруднику характеристику учёной степени.
        /// </summary>
        /// <param name="index">Индекс сотрудника в каталоге (с нуля).</param>
        /// <param name="area">Необязательная область наук.</param>
        /// <param name="title">Необязательная тема диссертации.</param>
        /// <param name="year">Необязательный год защиты диссертации.</param>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Выбрасывается, если индекс вне списка или год защиты указан некорректно.
        /// </exception>
        public virtual void AddDegree(int index, string area, string title, int? year)
        {
            Employee employee = GetEmployee(index);
            EmployeeDecorator decorator = new AcademicDegree(employee.Info, area, title, year);
            employee.ApplyDecorator(decorator);
        }

        /// <summary>
        /// Назначает выбранному сотруднику другую банковскую стратегию расчёта выплаты.
        /// </summary>
        /// <param name="index">Индекс сотрудника в каталоге (с нуля).</param>
        /// <param name="bankIndex">Индекс банковского сервиса с нуля.</param>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Выбрасывается, если индекс сотрудника или индекс банка выходит за допустимые пределы.
        /// </exception>
        public virtual void ChangeBank(int index, int bankIndex)
        {
            Employee employee = GetEmployee(index);

            if (bankIndex < 0 || bankIndex >= _banks.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(bankIndex), "Выбран несуществующий банк.");
            }

            employee.BankService = _banks[bankIndex];
        }

        /// <summary>
        /// Возвращает сотрудника по индексу для использования в текущем классе и классах-наследниках.
        /// </summary>
        /// <param name="index">Индекс сотрудника в каталоге (с нуля).</param>
        /// <returns>Экземпляр сотрудника.</returns>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Выбрасывается, если индекс выходит за пределы списка сотрудников.
        /// </exception>
        protected Employee GetEmployee(int index)
        {
            if (index < 0 || index >= _employees.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Сотрудник с таким индексом не найден.");
            }

            return _employees[index];
        }
    }
}