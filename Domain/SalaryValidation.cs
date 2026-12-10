using System;
namespace EmployeeLab6.Domain {
    /// <summary>
    /// Определяет единое правило допустимости исходной зарплаты для модели, стратегий и интерфейса.
    /// </summary>
    public static class SalaryValidation {
        /// <summary>
        /// Проверяет, что зарплата конечна и не отрицательна.
        /// </summary>
        /// <param name="value">Проверяемая сумма до комиссии.</param>
        /// <returns>Истина для конечной суммы не меньше нуля; иначе ложь.</returns>
        public static bool IsValid(double value) => value >= 0 && !double.IsInfinity(value);
        /// <summary>
        /// Отклоняет недопустимую зарплату до сохранения или расчёта.
        /// </summary>
        /// <param name="value">Проверяемая сумма до комиссии.</param>
        /// <exception cref="System.ArgumentOutOfRangeException">Сумма отрицательная, бесконечная или равна NaN.</exception>
        internal static void Check(double value) {
            // Сравнение value >= 0 также отклоняет NaN.
            if (!IsValid(value)) throw new ArgumentOutOfRangeException(nameof(value));
        }
    }
}
