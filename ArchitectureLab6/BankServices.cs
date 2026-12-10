using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArchitectureLab6

{
    /// <summary>Описывает банковский алгоритм расчёта выплаты.</summary>
    public interface IBankService
    {
        /// <summary>Название банковского сервиса.</summary>
        string Name { get; }

        /// <summary>Вычисляет сумму к перечислению после комиссии.</summary>
        /// <param name="baseSalary">Месячная зарплата до комиссии.</param>
        /// <returns>Сумма после удержания комиссии.</returns>
        double CalculateSalary(double baseSalary);
    }

    /// <summary>Стратегия перечисления зарплаты через Сбербанк.</summary>
    public sealed class Sberbank : IBankService
    {
        private const double CommissionRate = 0.01; // 1%.

        /// <inheritdoc />
        public string Name { get { return "Сбербанк"; } }

        /// <inheritdoc />
        public double CalculateSalary(double baseSalary)
        {
            SalaryValidation.Check(baseSalary); // Проверяем даже прямой вызов стратегии.
            return baseSalary * (1 - CommissionRate); // Оставляем 99% зарплаты.
        }
    }

    /// <summary>Стратегия перечисления зарплаты через Газпромбанк.</summary>
    public sealed class Gazprombank : IBankService
    {
        private const double CommissionRate = 0.015; // 1,5%.

        /// <inheritdoc />
        public string Name { get { return "Газпромбанк"; } }

        /// <inheritdoc />
        public double CalculateSalary(double baseSalary)
        {
            SalaryValidation.Check(baseSalary);
            return baseSalary * (1 - CommissionRate); // Оставляем 98,5% зарплаты.
        }
    }

    // Одно правило для модели, стратегий и интерфейса.
    internal static class SalaryValidation
    {
        internal static bool IsValid(double value)
        {
            // Ноль допустим. Отрицательные и не конечные числа — нет.
            return value >= 0 && !double.IsNaN(value) && !double.IsInfinity(value);
        }

        internal static void Check(double value)
        {
            if (!IsValid(value))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value), "Зарплата должна быть конечным неотрицательным числом.");
            }
        }
    }
}