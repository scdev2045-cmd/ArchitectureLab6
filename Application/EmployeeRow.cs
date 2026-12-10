namespace EmployeeLab6.Application {
    /// <summary>
    /// Представляет неизменяемый снимок данных для вывода в интерфейсе.
    /// </summary>
    public sealed class EmployeeRow {
        /// <summary>
        /// Создаёт снимок записи без передачи изменяемого сотрудника в интерфейс.
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="info">Должность и добавленные характеристики.</param>
        /// <param name="bank">Название текущего банка.</param>
        /// <param name="salary">Месячная сумма до комиссии.</param>
        /// <param name="payment">Сумма к перечислению, уже рассчитанная банком.</param>
        internal EmployeeRow(string name, string info, string bank, double salary, double payment) {
            Name = name;
            Info = info;
            Bank = bank;
            Salary = salary;
            Payment = payment;
        }
        /// <summary>
        /// Получает имя сотрудника на момент чтения записи.
        /// </summary>
        /// <value>Имя сотрудника.</value>
        public string Name { get; }
        /// <summary>
        /// Получает сформированное описание.
        /// </summary>
        /// <value>Должность и добавленные характеристики.</value>
        public string Info { get; }
        /// <summary>
        /// Получает название стратегии на момент чтения записи.
        /// </summary>
        /// <value>Название банковского сервиса.</value>
        public string Bank { get; }
        /// <summary>
        /// Получает исходную зарплату на момент чтения записи.
        /// </summary>
        /// <value>Месячная сумма до комиссии.</value>
        public double Salary { get; }
        /// <summary>
        /// Получает рассчитанную выплату на момент чтения записи.
        /// </summary>
        /// <value>Сумма к перечислению после комиссии.</value>
        public double Payment { get; }
    }
}
