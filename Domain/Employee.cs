using System;

namespace EmployeeLab6.Domain
{
    /// <summary>
    /// Базовый абстрактный класс сотрудника предприятия.
    /// Хранит основные данные, текущую банковскую стратегию и цепочку описания должности.
    /// </summary>
    public abstract class Employee
    {
        private IEmployeeInfo _info;
        private double _baseSalary;
        private IBankService _bankService;

        /// <summary>
        /// Инициализирует базовые поля сотрудника, его начальную должность и банковскую стратегию.
        /// </summary>
        /// <param name="name">Непустое имя сотрудника.</param>
        /// <param name="salary">Конечная неотрицательная базовая месячная зарплата.</param>
        /// <param name="bank">Начальная стратегия расчёта выплаты через банк.</param>
        /// <param name="position">Непустое название должности сотрудника.</param>
        /// <exception cref="System.ArgumentException">
        /// Выбрасывается, если имя или название должности пусты либо состоят из пробелов.
        /// </exception>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Выбрасывается, если зарплата отрицательная, бесконечная или равна NaN.
        /// </exception>
        /// <exception cref="System.ArgumentNullException">
        /// Выбрасывается, если банковский сервис равен <c>null</c>.
        /// </exception>
        protected Employee(string name, double salary, IBankService bank, string position)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя сотрудника не может быть пустым.", nameof(name));
            }

            Name = name.Trim();
            BaseSalary = salary;
            BankService = bank;
            _info = new PositionInfo(position);
        }

        /// <summary>
        /// Получает имя сотрудника.
        /// </summary>
        /// <value>Непустое имя сотрудника без лишних пробелов по краям.</value>
        public string Name { get; }

        /// <summary>
        /// Получает или задаёт базовую месячную зарплату сотрудника.
        /// </summary>
        /// <value>Конечное неотрицательное число.</value>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Выбрасывается при попытке установить отрицательное, бесконечное или NaN-значение.
        /// </exception>
        public double BaseSalary
        {
            get { return _baseSalary; }
            set
            {
                SalaryValidation.Check(value);
                _baseSalary = value;
            }
        }

        /// <summary>
        /// Получает или заменяет текущую стратегию перечисления зарплаты без пересоздания сотрудника.
        /// </summary>
        /// <value>Активная реализация интерфейса <see cref="IBankService"/>.</value>
        /// <exception cref="System.ArgumentNullException">
        /// Выбрасывается при попытке присвоить <c>null</c>.
        /// </exception>
        public IBankService BankService
        {
            get { return _bankService; }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(value));
                }

                _bankService = value;
            }
        }

        /// <summary>
        /// Получает текущий компонент описания сотрудника для дальнейшего оборачивания декоратором.
        /// </summary>
        /// <value>Текущий верхний элемент цепочки <see cref="IEmployeeInfo"/>.</value>
        public IEmployeeInfo Info
        {
            get { return _info; }
        }

        /// <summary>
        /// Возвращает текстовую информацию о должности сотрудника и всех его характеристиках.
        /// </summary>
        /// <returns>Строка с названием должности и добавленными сведениями.</returns>
        public virtual string GetInfo()
        {
            return _info.GetInfo();
        }

        /// <summary>
        /// Проверяет, добавлена ли сотруднику характеристика с указанным ключом.
        /// </summary>
        /// <param name="featureKey">Текстовый ключ проверяемой характеристики.</param>
        /// <returns>
        /// Возвращает <c>true</c>, если характеристика присутствует у сотрудника; иначе — <c>false</c>.
        /// </returns>
        public virtual bool HasFeature(string featureKey)
        {
            return _info.HasFeature(featureKey);
        }

        /// <summary>
        /// Вычисляет итоговую сумму к перечислению с использованием текущей банковской стратегии.
        /// </summary>
        /// <returns>Итоговая выплата сотруднику.</returns>
        public virtual double CalculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }

        /// <summary>
        /// Применяет новый декоратор к текущему описанию сотрудника, сохраняя его тип и состояние.
        /// </summary>
        /// <param name="decoratedInfo">Декоратор, созданный поверх текущего значения свойства <see cref="Info"/>.</param>
        /// <exception cref="System.ArgumentNullException">
        /// Выбрасывается, если параметр <paramref name="decoratedInfo"/> равен <c>null</c>.
        /// </exception>
        /// <exception cref="System.ArgumentException">
        /// Выбрасывается, если переданный декоратор не оборачивает текущее описание данного сотрудника.
        /// </exception>
        public virtual void ApplyDecorator(EmployeeDecorator decoratedInfo)
        {
            if (decoratedInfo == null)
            {
                throw new ArgumentNullException(nameof(decoratedInfo));
            }

            if (decoratedInfo.InnerInfo != _info)
            {
                throw new ArgumentException(
                    "Декоратор должен оборачивать текущее описание данного сотрудника.",
                    nameof(decoratedInfo));
            }

            _info = decoratedInfo;
        }
    }
}