namespace EmployeeLab6.Domain {
    /// <summary>
    /// Представляет научного сотрудника и оставляет отдельный тип для будущих операций этой должности.
    /// </summary>
    public sealed class Scientist : Employee {
        /// <summary>
        /// Создаёт сотрудника с должностью научного сотрудника.
        /// </summary>
        /// <param name="name">Непустое имя сотрудника.</param>
        /// <param name="salary">Конечная неотрицательная зарплата до комиссии.</param>
        /// <param name="bank">Начальная банковская стратегия.</param>
        /// <exception cref="System.ArgumentException">Имя пустое или состоит из пробелов.</exception>
        /// <exception cref="System.ArgumentOutOfRangeException">Зарплата отрицательная или неконечная.</exception>
        /// <exception cref="System.ArgumentNullException">Банковская стратегия не передана.</exception>
        public Scientist(string name, double salary, IBankService bank)
            : base(name, salary, bank, "Научный сотрудник") { }
    }
}
