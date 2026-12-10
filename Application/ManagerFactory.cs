using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeLab6.Domain;

namespace EmployeeLab6.Application
{
    /// <summary>
    /// Фабрика для создания сотрудников должности «Менеджер».
    /// </summary>
    public class ManagerFactory : IEmployeeFactory
    {
        /// <summary>
        /// Получает название должности менеджера.
        /// </summary>
        /// <value>Строка «Менеджер».</value>
        public virtual string PositionName
        {
            get { return "Менеджер"; }
        }

        /// <summary>
        /// Создаёт нового менеджера с указанными параметрами.
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="salary">Базовая месячная зарплата.</param>
        /// <param name="bank">Начальная банковская стратегия.</param>
        /// <returns>Экземпляр класса <see cref="Manager"/>.</returns>
        public virtual Employee Create(string name, double salary, IBankService bank)
        {
            return new Manager(name, salary, bank);
        }
    }
}