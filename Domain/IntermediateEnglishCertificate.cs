using System;
using System.Globalization;
namespace EmployeeLab6.Domain {
    /// <summary>
    /// Дополняет описание уровнем Intermediate и необязательными сведениями о сертификате.
    /// </summary>
    public sealed class IntermediateEnglishCertificate : EmployeeDecorator {
        /// <summary>
        /// Получает название подтверждающего сертификата.
        /// </summary>
        /// <value>Название без крайних пробелов либо пустая строка, если оно не указано.</value>
        public string ExaminationTitle { get; }
        /// <summary>
        /// Получает дату подтверждающего сертификата.
        /// </summary>
        /// <value>Дата без времени или null, если дата не указана.</value>
        public DateTime? CertificateDate { get; }
        /// <summary>
        /// Получает год из полной даты сертификата, не храня его отдельно.
        /// </summary>
        /// <value>Год сертификата либо null, если дата не указана.</value>
        public int? YearOfCertificate => CertificateDate?.Year;
        /// <summary>
        /// Создаёт декоратор английского с необязательными сведениями о сертификате.
        /// </summary>
        /// <param name="inner">Предыдущее описание сотрудника.</param>
        /// <param name="title">Название сертификата; null и пустая строка означают отсутствие названия.</param>
        /// <param name="date">Дата сертификата или null; время не сохраняется.</param>
        /// <exception cref="System.ArgumentNullException">Предыдущее описание не передано.</exception>
        /// <exception cref="System.ArgumentOutOfRangeException">Дата сертификата позже сегодняшней.</exception>
        public IntermediateEnglishCertificate(IEmployeeInfo inner, string title, DateTime? date) : base(inner) {
            if (date.HasValue && date.Value.Date > DateTime.Today)
                throw new ArgumentOutOfRangeException(nameof(date), "Дата не может быть в будущем.");
            ExaminationTitle = (title ?? "").Trim(); // Пустая строка означает отсутствие сведений.
            CertificateDate = date?.Date;
        }
        /// <summary>
        /// Формирует текст об английском и добавляет только заполненные сведения о сертификате.
        /// </summary>
        /// <returns>Уровень Intermediate, при наличии — название и дата сертификата.</returns>
        protected override string GetDetails() {
            string text = "английский: Intermediate";
            if (ExaminationTitle.Length > 0) text += ", сертификат: " + ExaminationTitle;
            if (CertificateDate.HasValue)
                text += ", дата: " + CertificateDate.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
            return text;
        }
    }
}
