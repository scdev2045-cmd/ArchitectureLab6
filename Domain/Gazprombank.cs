namespace EmployeeLab6.Domain {
    /// <summary>
    /// Реализует расчёт выплаты через Газпромбанк с комиссией 1,5 %.
    /// </summary>
    public sealed class Gazprombank : IBankService {
        /// <summary>
        /// Получает название банковской стратегии.
        /// </summary>
        /// <value>Газпромбанк.</value>
        public string Name => "Газпромбанк";
        /// <summary>
        /// Удерживает комиссию Газпромбанка в размере 1,5 % месячной зарплаты.
        /// </summary>
        /// <param name="baseSalary">Конечная неотрицательная зарплата до комиссии.</param>
        /// <returns>98,5 % исходной зарплаты без отдельного округления до копеек.</returns>
        /// <exception cref="System.ArgumentOutOfRangeException">Зарплата отрицательная, бесконечная или равна NaN.</exception>
        public double CalculateSalary(double baseSalary) {
            SalaryValidation.Check(baseSalary); // Проверяем даже прямой вызов стратегии.
            return baseSalary * (1 - 0.015); // Оставляем сумму после комиссии.
        }
    }
}
