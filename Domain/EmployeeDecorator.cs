using System;
namespace EmployeeLab6.Domain {
    /// <summary>
    /// Дополняет описание сотрудника, не наследуя его состояние и банковскую стратегию.
    /// </summary>
    public abstract class EmployeeDecorator : IEmployeeInfo {
        private readonly IEmployeeInfo _inner; // Ссылка закрыта и не заменяется.
        /// <summary>
        /// Сохраняет ссылку на предыдущий компонент описания.
        /// </summary>
        /// <param name="inner">Исходное описание должности или ранее добавленный декоратор.</param>
        /// <exception cref="System.ArgumentNullException">Предыдущий компонент не передан.</exception>
        protected EmployeeDecorator(IEmployeeInfo inner) {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }
        /// <summary>
        /// Добавляет сведения текущего декоратора к уже сформированному описанию.
        /// </summary>
        /// <returns>Прежнее описание и сведения текущей характеристики, разделённые точкой с запятой.</returns>
        public string GetInfo() => _inner.GetInfo() + "; " + GetDetails();
        /// <summary>
        /// Формирует текст только текущей характеристики, не повторяя предыдущее описание.
        /// </summary>
        /// <returns>Текст характеристики, добавляемый к описанию сотрудника.</returns>
        protected abstract string GetDetails();
    }
}
