namespace EmployeeLab6.Domain
{
    /// <summary>
    /// Реализует стратегию перечисления зарплаты через сервис Сбербанка с удержанием комиссии 1%.
    /// </summary>
    public class Sberbank : IBankService
    {
        private const double CommissionRate = 0.01;

        /// <summary>
        /// Получает название банковского сервиса Сбербанк.
        /// </summary>
        /// <value>Строка «Сбербанк».</value>
        public virtual string Name
        {
            get { return "Сбербанк"; }
        }

        /// <summary>
        /// Рассчитывает сумму к перечислению через Сбербанк за вычетом комиссии 1%.
        /// </summary>
        /// <param name="baseSalary">Базовая месячная зарплата сотрудника до удержания комиссии.</param>
        /// <returns>Сумма к перечислению, равная 99% от базовой зарплаты.</returns>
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