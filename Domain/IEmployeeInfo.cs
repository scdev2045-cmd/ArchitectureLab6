namespace EmployeeLab6.Domain {
    /// <summary>
    /// Представляет источник описания сотрудника, которое можно дополнить без изменения самого сотрудника.
    /// </summary>
    public interface IEmployeeInfo {
        /// <summary>
        /// Формирует текстовое описание сотрудника.
        /// </summary>
        /// <returns>Текст должности и, при наличии, дополнительных характеристик.</returns>
        string GetInfo();
    }
}
