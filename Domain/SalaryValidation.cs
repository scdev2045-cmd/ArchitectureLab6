using System;

namespace EmployeeLab6.Domain
{
    /// <summary>
    /// Предоставляет единые правила проверки корректности базовой зарплаты сотрудника.
    /// </summary>
    public static class SalaryValidation
    {
        /// <summary>
        /// Проверяет, является ли переданное значение допустимой базовой зарплатой.
        /// </summary>
        /// <param name="value">Проверяемая сумма месячной зарплаты.</param>
        /// <returns>
        /// Возвращает <c>true</c>, если сумма конечна и не меньше нуля; в противном случае — <c>false</c>.
        /// </returns>
        public static bool IsValid(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                return false;
            }

            if (value < 0)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Проверяет допустимость суммы зарплаты и выбрасывает исключение при нарушении правил.
        /// </summary>
        /// <param name="value">Проверяемая сумма месячной зарплаты.</param>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Выбрасывается, если зарплата меньше нуля, равна бесконечности или NaN.
        /// </exception>
        public static void Check(double value)
        {
            if (!IsValid(value))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Зарплата должна быть конечным неотрицательным числом.");
            }
        }
    }
}