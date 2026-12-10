using System;
namespace EmployeeLab6.Domain {
    // Начальный компонент: только название должности.
    /// <summary>
    /// Представляет начальное описание без дополнительных характеристик.
    /// </summary>
    internal sealed class PositionInfo : IEmployeeInfo {
        private readonly string _title;
        /// <summary>
        /// Сохраняет непустое название должности.
        /// </summary>
        /// <param name="title">Название должности, которое будет началом описания.</param>
        /// <exception cref="System.ArgumentException">Название отсутствует или состоит только из пробельных символов.</exception>
        internal PositionInfo(string title) {
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException(nameof(title));
            _title = title;
        }
        /// <summary>
        /// Возвращает начальное описание сотрудника.
        /// </summary>
        /// <returns>Название должности без дополнительных характеристик.</returns>
        string IEmployeeInfo.GetInfo() => _title;
    }
}
