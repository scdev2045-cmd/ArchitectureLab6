namespace EmployeeLab6.Domain {
    /// <summary>
    /// Реализует расчёт выплаты через Сбербанк с комиссией 1 %.
    /// </summary>
    public sealed class Sberbank : IBankService {
        /// <summary>
        /// Получает название банковской стратегии.
        /// </summary>
        /// <value>Сбербанк.</value>
        public string Name => "Сбербанк";
        /// <summary>
        /// Удерживает комиссию Сбербанка в размере 1 % месячной зарплаты.
        /// </summary>
        /// <param name="baseSalary">Конечная неотрицательная зарплата до комиссии.</param>
        /// <returns>99 % исходной зарплаты без отдельного округления до копеек.</returns>
        /// <exception cref="System.ArgumentOutOfRangeException">Зарплата отрицательная, бесконечная или равна NaN.</exception>
        public double CalculateSalary(double baseSalary) {
            SalaryValidation.Check(baseSalary); // Проверяем даже прямой вызов стратегии.
            return baseSalary * (1 - 0.01); // Оставляем сумму после комиссии.
        }
    }
}
