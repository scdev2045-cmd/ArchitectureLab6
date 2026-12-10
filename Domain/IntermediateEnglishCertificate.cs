using System;
using System.Globalization;

namespace EmployeeLab6.Domain
{
    /// <summary>
    /// Декоратор, добавляющий к описанию сотрудника знание английского языка на уровне Intermediate
    /// и необязательные сведения о подтверждающем сертификате.
    /// </summary>
    public class IntermediateEnglishCertificate : EmployeeDecorator
    {
        /// <summary>
        /// Ключ характеристики знания английского языка уровня Intermediate.
        /// </summary>
        public const string FeatureKeyName = "EnglishIntermediate";

        /// <summary>
        /// Получает наименование подтверждающего сертификата.
        /// </summary>
        /// <value>Название сертификата либо пустая строка, если оно не указано.</value>
        public string ExaminationTitle { get; }

        /// <summary>
        /// Получает полную дату выдачи подтверждающего сертификата.
        /// </summary>
        /// <value>Дата сертификата без времени либо <c>null</c>, если дата не указана.</value>
        public DateTime? CertificateDate { get; }

        /// <summary>
        /// Получает год выдачи сертификата, вычисленный из его полной даты.
        /// </summary>
        /// <value>Год выдачи либо <c>null</c>, если дата сертификата не указана.</value>
        public int? YearOfCertificate
        {
            get
            {
                if (CertificateDate.HasValue)
                {
                    return CertificateDate.Value.Year;
                }

                return null;
            }
        }

        /// <summary>
        /// Создаёт декоратор уровня английского Intermediate с необязательными данными сертификата.
        /// </summary>
        /// <param name="inner">Предыдущее описание сотрудника.</param>
        /// <param name="title">Наименование сертификата (может быть пустым или <c>null</c>).</param>
        /// <param name="date">Дата выдачи сертификата (не позднее сегодняшнего дня) либо <c>null</c>.</param>
        /// <exception cref="System.ArgumentNullException">
        /// Выбрасывается, если параметр <paramref name="inner"/> равен <c>null</c>.
        /// </exception>
        /// <exception cref="System.InvalidOperationException">
        /// Выбрасывается, если характеристика английского Intermediate уже добавлена сотруднику.
        /// </exception>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Выбрасывается, если дата сертификата находится в будущем.
        /// </exception>
        public IntermediateEnglishCertificate(IEmployeeInfo inner, string title, DateTime? date)
            : base(inner, FeatureKeyName)
        {
            if (inner.HasFeature(FeatureKeyName))
            {
                throw new InvalidOperationException(
                    "У сотрудника уже добавлено знание английского языка уровня Intermediate.");
            }

            if (date.HasValue && date.Value.Date > DateTime.Today)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(date),
                    "Дата сертификата не может быть позже сегодняшнего дня.");
            }

            if (title == null)
            {
                ExaminationTitle = string.Empty;
            }
            else
            {
                ExaminationTitle = title.Trim();
            }

            if (date.HasValue)
            {
                CertificateDate = date.Value.Date;
            }
            else
            {
                CertificateDate = null;
            }
        }

        /// <summary>
        /// Формирует текст о владении английским языком и добавляет заполненные данные сертификата.
        /// </summary>
        /// <returns>Строка с уровнем языка и, при наличии, наименованием и датой сертификата.</returns>
        protected override string GetDetails()
        {
            string text = "английский: Intermediate";

            if (ExaminationTitle.Length > 0)
            {
                text = text + ", сертификат: " + ExaminationTitle;
            }

            if (CertificateDate.HasValue)
            {
                string formattedDate = CertificateDate.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
                text = text + ", дата: " + formattedDate;
            }

            return text;
        }
    }
}