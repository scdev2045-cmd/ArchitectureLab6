using System;

namespace EmployeeLab6.Domain
{
    /// <summary>
    /// Декоратор, добавляющий к описанию сотрудника сведения о наличии учёной степени.
    /// </summary>
    public class AcademicDegree : EmployeeDecorator
    {
        /// <summary>
        /// Ключ характеристики наличия учёной степени.
        /// </summary>
        public const string FeatureKeyName = "AcademicDegree";

        /// <summary>
        /// Получает область наук, по которой защищена диссертация.
        /// </summary>
        /// <value>Название области наук либо пустая строка, если оно не указано.</value>
        public string ScienceArea { get; }

        /// <summary>
        /// Получает тему диссертационной работы.
        /// </summary>
        /// <value>Тема диссертации либо пустая строка, если она не указана.</value>
        public string DissertationTitle { get; }

        /// <summary>
        /// Получает год защиты диссертации.
        /// </summary>
        /// <value>Год защиты от 1 до текущего года включительно либо <c>null</c>.</value>
        public int? Year { get; }

        /// <summary>
        /// Создаёт декоратор учёной степени с необязательными сведениями о защите диссертации.
        /// </summary>
        /// <param name="inner">Предыдущее описание сотрудника.</param>
        /// <param name="area">Область наук (может быть пустой или <c>null</c>).</param>
        /// <param name="title">Тема диссертационной работы (может быть пустой или <c>null</c>).</param>
        /// <param name="year">Год защиты диссертации либо <c>null</c>.</param>
        /// <exception cref="System.ArgumentNullException">
        /// Выбрасывается, если параметр <paramref name="inner"/> равен <c>null</c>.
        /// </exception>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Выбрасывается, если указанный год меньше 1 или больше текущего года.
        /// </exception>
        public AcademicDegree(IEmployeeInfo inner, string area, string title, int? year)
            : base(inner, FeatureKeyName)
        {
            if (year.HasValue && (year.Value < 1 || year.Value > DateTime.Today.Year))
            {
                throw new ArgumentOutOfRangeException(nameof(year), "Недопустимый год защиты диссертации.");
            }

            if (area == null)
            {
                ScienceArea = string.Empty;
            }
            else
            {
                ScienceArea = area.Trim();
            }

            if (title == null)
            {
                DissertationTitle = string.Empty;
            }
            else
            {
                DissertationTitle = title.Trim();
            }

            Year = year;
        }

        /// <summary>
        /// Формирует текст о наличии учёной степени и добавляет заполненные сведения о диссертации.
        /// </summary>
        /// <returns>Строка с информацией об учёной степени и указанными параметрами защиты.</returns>
        protected override string GetDetails()
        {
            string text = "есть учёная степень";

            if (ScienceArea.Length > 0)
            {
                text = text + ", область: " + ScienceArea;
            }

            if (DissertationTitle.Length > 0)
            {
                text = text + ", тема: " + DissertationTitle;
            }

            if (Year.HasValue)
            {
                text = text + ", год защиты: " + Year.Value;
            }

            return text;
        }
    }
}