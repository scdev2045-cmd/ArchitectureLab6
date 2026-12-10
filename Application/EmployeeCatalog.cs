using System;
using System.Collections.Generic;
using EmployeeLab6.Domain;
namespace EmployeeLab6.Application {
    /// <summary>
    /// Хранит записи сотрудников в памяти и предоставляет операции над ними по индексу.
    /// </summary>
    public sealed class EmployeeCatalog {
        private readonly List<Employee> _employees = new List<Employee>();
        /// <summary>
        /// Получает текущее количество записей.
        /// </summary>
        /// <value>Число записей в каталоге.</value>
        public int Count => _employees.Count;
        /// <summary>
        /// Добавляет существующего сотрудника без копирования его состояния.
        /// </summary>
        /// <param name="employee">Сотрудник, который будет добавлен в конец списка.</param>
        /// <exception cref="System.ArgumentNullException">Сотрудник не передан.</exception>
        public void Add(Employee employee) {
            _employees.Add(employee ?? throw new ArgumentNullException(nameof(employee)));
        }
        /// <summary>
        /// Формирует снимок выбранной записи, включая расчёт выплаты через текущий банк.
        /// </summary>
        /// <param name="index">Индекс записи с нуля.</param>
        /// <returns>Неизменяемый снимок данных для отображения.</returns>
        /// <exception cref="System.ArgumentOutOfRangeException">Индекс находится вне списка.</exception>
        public EmployeeRow Read(int index) {
            Employee e = _employees[index];
            return new EmployeeRow(e.Name, e.GetInfo(), e.BankService.Name, e.BaseSalary, e.CalculateSalary());
        }
        /// <summary>
        /// Добавляет английский к описанию существующего сотрудника.
        /// </summary>
        /// <param name="index">Индекс записи с нуля.</param>
        /// <param name="title">Необязательное название сертификата.</param>
        /// <param name="date">Необязательная дата сертификата.</param>
        /// <exception cref="System.ArgumentOutOfRangeException">Индекс находится вне списка или дата позже сегодняшней.</exception>
        public void AddEnglish(int index, string title, DateTime? date) {
            _employees[index].AddInfo(info => new IntermediateEnglishCertificate(info, title, date));
        }
        /// <summary>
        /// Добавляет учёную степень к описанию существующего сотрудника.
        /// </summary>
        /// <param name="index">Индекс записи с нуля.</param>
        /// <param name="area">Необязательная область науки.</param>
        /// <param name="title">Необязательная тема диссертации.</param>
        /// <param name="year">Необязательный год защиты.</param>
        /// <exception cref="System.ArgumentOutOfRangeException">Индекс находится вне списка или год не находится в диапазоне от 1 до текущего года.</exception>
        public void AddDegree(int index, string area, string title, int? year) {
            _employees[index].AddInfo(info => new AcademicDegree(info, area, title, year));
        }
        /// <summary>
        /// Назначает выбранному сотруднику другую стратегию расчёта.
        /// </summary>
        /// <param name="index">Индекс записи с нуля.</param>
        /// <param name="bank">Новая банковская стратегия.</param>
        /// <exception cref="System.ArgumentOutOfRangeException">Индекс находится вне списка.</exception>
        /// <exception cref="System.ArgumentNullException">Банковская стратегия не передана.</exception>
        public void ChangeBank(int index, IBankService bank) {
            _employees[index].BankService = bank;
        }
    }
}
