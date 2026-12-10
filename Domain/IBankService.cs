namespace EmployeeLab6.Domain {
    /// <summary>
    /// Определяет контракт стратегии расчёта выплаты через банк.
    /// </summary>
    public interface IBankService {
        /// <summary>
        /// Получает название банковского сервиса.
        /// </summary>
        /// <value>Название банка для отображения пользователю.</value>
        string Name { get; }
        /// <summary>
        /// Рассчитывает сумму к перечислению по правилам текущей стратегии.
        /// </summary>
        /// <param name="baseSalary">Конечная неотрицательная месячная зарплата до комиссии.</param>
        /// <returns>Сумма к перечислению после удержания комиссии.</returns>
        /// <exception cref="System.ArgumentOutOfRangeException">Зарплата отрицательная, бесконечная или равна NaN.</exception>
        double CalculateSalary(double baseSalary);
    }
}
