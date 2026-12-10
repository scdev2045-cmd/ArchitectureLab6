namespace EmployeeLab6.Domain
{
    /// <summary>
    /// Представляет сотрудника на должности научного сотрудника.
    /// Отдельный класс подготовлен для добавления уникального функционала должности в будущем.
    /// </summary>
    public class Scientist : Employee
    {
        /// <summary>
        /// Создаёт нового сотрудника на должности научного сотрудника.
        /// </summary>
        /// <param name="name">Непустое имя сотрудника.</param>
        /// <param name="salary">Конечная неотрицательная базовая зарплата.</param>
        /// <param name="bank">Начальная банковская стратегия.</param>
        /// <exception cref="System.ArgumentException">
        /// Выбрасывается, если имя пустое или состоит из пробелов.
        /// </exception>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Выбрасывается, если зарплата отрицательная, бесконечная или равна NaN.
        /// </exception>
        /// <exception cref="System.ArgumentNullException">
        /// Выбрасывается, если банковская стратегия равна <c>null</c>.
        /// </exception>
        public Scientist(string name, double salary, IBankService bank)
            : base(name, salary, bank, "Научный сотрудник")
        {
        }
    }
}