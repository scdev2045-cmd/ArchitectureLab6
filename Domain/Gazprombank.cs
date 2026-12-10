namespace EmployeeLab6.Domain
{
    /// <summary>
    /// Реализует стратегию перечисления зарплаты через сервис Газпромбанка с удержанием комиссии 1,5%.
    /// </summary>
    public class Gazprombank : IBankService
    {
        private const double CommissionRate = 0.015;

        /// <summary>
        /// Получает название банковского сервиса Газпромбанк.
        /// </summary>
        /// <value>Строка «Газпромбанк».</value>
        public virtual string Name
        {
            get { return "Газпромбанк"; }
        }

        /// <summary>
        /// Рассчитывает сумму к перечислению через Газпромбанк за вычетом комиссии 1,5%.
        /// </summary>
        /// <param name="baseSalary">Базовая месячная зарплата сотрудника до удержания комиссии.</param>
        /// <returns>Сумма к перечислению, равная 98,5% от базовой зарплаты.</returns>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Выбрасывается, если передана отрицательная, бесконечная или некорректная (NaN) зарплата.
        /// </exception>
        public virtual double CalculateSalary(double baseSalary)
        {
            SalaryValidation.Check(baseSalary);
            return baseSalary * (1.0 - CommissionRate);
        }
    }
}