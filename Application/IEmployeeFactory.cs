using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using EmployeeLab6.Domain;

namespace EmployeeLab6.Application
{
    /// <summary>
    /// Определяет фабрику для создания сотрудника конкретной должности.
    /// Позволяет добавлять новые должности без изменения каталога и интерфейса.
    /// </summary>
    public interface IEmployeeFactory
    {
        /// <summary>
        /// Получает отображаемое название должности, которую создаёт фабрика.
        /// </summary>
        /// <value>Название должности для отображения в меню.</value>
        string PositionName { get; }

        /// <summary>
        /// Создаёт экземпляр сотрудника соответствующей должности.
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="salary">Базовая месячная зарплата.</param>
        /// <param name="bank">Начальная банковская стратегия.</param>
        /// <returns>Созданный объект сотрудника.</returns>
        Employee Create(string name, double salary, IBankService bank);
    }
}