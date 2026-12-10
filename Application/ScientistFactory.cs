using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeLab6.Domain;

namespace EmployeeLab6.Application
{
    /// <summary>
    /// Фабрика для создания сотрудников должности «Научный сотрудник».
    /// </summary>
    public class ScientistFactory : IEmployeeFactory
    {
        /// <summary>
        /// Получает название должности научного сотрудника.
        /// </summary>
        /// <value>Строка «Научный сотрудник».</value>
        public virtual string PositionName
        {
            get { return "Научный сотрудник"; }
        }

        /// <summary>
        /// Создаёт нового научного сотрудника с указанными параметрами.
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="salary">Базовая месячная зарплата.</param>
        /// <param name="bank">Начальная банковская стратегия.</param>
        /// <returns>Экземпляр класса <see cref="Scientist"/>.</returns>
        public virtual Employee Create(string name, double salary, IBankService bank)
        {
            return new Scientist(name, salary, bank);
        }
    }
}