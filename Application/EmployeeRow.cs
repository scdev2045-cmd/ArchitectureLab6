namespace EmployeeLab6.Application
{
    /// <summary>
    /// DTO объект, представляющий неизменяемый снимок данных сотрудника для отображения в интерфейсе
    /// </summary>
    public class EmployeeRow
    {
        /// <summary>
        /// Создаёт снимок данных сотрудника для передачи в слой представления.
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="info">Должность и все добавленные характеристики.</param>
        /// <param name="bank">Название текущего банковского сервиса.</param>
        /// <param name="salary">Базовая месячная зарплата.</param>
        /// <param name="payment">Итоговая сумма к перечислению, рассчитанная банком.</param>
        public EmployeeRow(string name, string info, string bank, double salary, double payment)
        {
            Name = name;
            Info = info;
            Bank = bank;
            Salary = salary;
            Payment = payment;
        }

        /// <summary>
        /// Получает имя сотрудника.
        /// </summary>
        /// <value>Строка с именем сотрудника.</value>
        public string Name { get; }

        /// <summary>
        /// Получает полное текстовое описание должности и характеристик сотрудника.
        /// </summary>
        /// <value>Строка, сформированная методом <c>GetInfo()</c>.</value>
        public string Info { get; }

        /// <summary>
        /// Получает название текущего банковского сервиса сотрудника.
        /// </summary>
        /// <value>Название банка.</value>
        public string Bank { get; }

        /// <summary>
        /// Получает базовую месячную зарплату сотрудника.
        /// </summary>
        /// <value>Сумма зарплаты до расчёта банковским сервисом.</value>
        public double Salary { get; }

        /// <summary>
        /// Получает итоговую сумму к выплате сотруднику.
        /// </summary>
        /// <value>Сумма к перечислению после расчёта текущей стратегией.</value>
        public double Payment { get; }
    }
}