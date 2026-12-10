using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeLab6.Domain;


namespace EmployeeLab6.Application
{
    /// <summary>
    /// Создаёт и настраивает каталог сотрудников со стандартным набором банков и должностей.
    /// Позволяет слою представления получать готовый каталог без прямой ссылки на слой домена.
    /// </summary>
    public static class CatalogFactory
    {
        /// <summary>
        /// Создаёт каталог с банками Сбербанк и Газпромбанк и должностями Инженер, Менеджер и Научный сотрудник.
        /// </summary>
        /// <returns>Настроенный экземпляр каталога, реализующий <see cref="IEmployeeCatalog"/>.</returns>
        public static IEmployeeCatalog CreateDefault()
        {
            List<IBankService> banks = new List<IBankService>();
            banks.Add(new Sberbank());
            banks.Add(new Gazprombank());

            List<IEmployeeFactory> positionFactories = new List<IEmployeeFactory>();
            positionFactories.Add(new EngineerFactory());
            positionFactories.Add(new ManagerFactory());
            positionFactories.Add(new ScientistFactory());

            return new EmployeeCatalog(banks, positionFactories);
        }
    }
}