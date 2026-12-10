using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeLab6.Domain;

namespace EmployeeLab6.Application
{
    /// <summary>
    /// Фабрика для создания сотрудников должности «Инженер».
    /// </summary>
    public class EngineerFactory : IEmployeeFactory
    {
        /// <summary>
        /// Получает название должности инженера.
        /// </summary>
        /// <value>Строка «Инженер».</value>
        public virtual string PositionName
        {
            get { return "Инженер"; }
        }

        /// <summary>
        /// Создаёт нового инженера с указанными параметрами.
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="salary">Базовая месячная зарплата.</param>
        /// <param name="bank">Начальная банковская стратегия.</param>
        /// <returns>Экземпляр класса <see cref="Engineer"/>.</returns>
        public virtual Employee Create(string name, double salary, IBankService bank)
        {
            return new Engineer(name, salary, bank);
        }
    }
}