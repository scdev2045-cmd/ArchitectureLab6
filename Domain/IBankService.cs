namespace EmployeeLab6.Domain
{
    /// <summary>
    /// Определяет общий контракт стратегии расчёта выплаты сотрудника через банковский сервис.
    /// </summary>
    public interface IBankService
    {
        /// <summary>
        /// Получает название банковского сервиса для отображения пользователю.
        /// </summary>
        /// <value>Строка с наименованием банковского сервиса.</value>
        string Name { get; }

        /// <summary>
        /// Вычисляет итоговую сумму к перечислению сотруднику по правилам выбранного банковского сервиса.
        /// </summary>
        /// <param name="baseSalary">Базовая месячная зарплата сотрудника до расчёта.</param>
        /// <returns>Итоговая сумма к перечислению.</returns>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Выбрасывается, если передана отрицательная, бесконечная или некорректная (NaN) сумма.
        /// </exception>
        double CalculateSalary(double baseSalary);
    }
}