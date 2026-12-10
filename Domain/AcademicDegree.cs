using System;
namespace EmployeeLab6.Domain {
    /// <summary>
    /// Дополняет описание сведениями об учёной степени и защите диссертации.
    /// </summary>
    public sealed class AcademicDegree : EmployeeDecorator {
        /// <summary>
        /// Получает область науки.
        /// </summary>
        /// <value>Название области либо пустая строка, если оно не указано.</value>
        public string ScienceArea { get; }
        /// <summary>
        /// Получает тему диссертации.
        /// </summary>
        /// <value>Тема либо пустая строка, если она не указана.</value>
        public string DissertationTitle { get; }
        /// <summary>
        /// Получает год защиты.
        /// </summary>
        /// <value>Год от 1 до текущего года включительно либо null.</value>
        public int? Year { get; }
        /// <summary>
        /// Создаёт декоратор учёной степени с необязательными сведениями о защите.
        /// </summary>
        /// <param name="inner">Предыдущее описание сотрудника.</param>
        /// <param name="area">Область науки; null и пустая строка означают отсутствие сведений.</param>
        /// <param name="title">Тема диссертации; null и пустая строка означают отсутствие сведений.</param>
        /// <param name="year">Год защиты или null, если год не указан.</param>
        /// <exception cref="System.ArgumentNullException">Предыдущее описание не передано.</exception>
        /// <exception cref="System.ArgumentOutOfRangeException">Год меньше 1 или больше текущего года.</exception>
        public AcademicDegree(IEmployeeInfo inner, string area, string title, int? year) : base(inner) {
            if (year.HasValue && (year.Value < 1 || year.Value > DateTime.Today.Year))
                throw new ArgumentOutOfRangeException(nameof(year), "Недопустимый год защиты.");
            ScienceArea = (area ?? "").Trim();
            DissertationTitle = (title ?? "").Trim();
            Year = year;
        }
        /// <summary>
        /// Формирует текст об учёной степени и добавляет только заполненные сведения о защите.
        /// </summary>
        /// <returns>Сообщение о наличии степени с указанными областью, темой и годом.</returns>
        protected override string GetDetails() {
            string text = "есть учёная степень";
            if (ScienceArea.Length > 0) text += ", область: " + ScienceArea;
            if (DissertationTitle.Length > 0) text += ", тема: " + DissertationTitle;
            if (Year.HasValue) text += ", год защиты: " + Year.Value;
            return text;
        }
    }
}
