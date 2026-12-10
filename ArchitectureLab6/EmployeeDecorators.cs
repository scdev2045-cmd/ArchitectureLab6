using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArchitectureLab6

{
    /// <summary>Добавляет поведение сотруднику, не копируя его состояние.</summary>
    public abstract class EmployeeDecorator : Employee
    {
        /// <summary>Сотрудник или предыдущий декоратор в цепочке.</summary>
        protected Employee WrappedEmployee { get; }

        /// <summary>Сохраняет ссылку на оборачиваемого сотрудника.</summary>
        protected EmployeeDecorator(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee));
            }

            WrappedEmployee = employee; // Храним ссылку, а не копию сотрудника.
        }

        /// <inheritdoc />
        public sealed override string Name
        {
            get { return WrappedEmployee.Name; }
        }

        /// <inheritdoc />
        public sealed override double BaseSalary
        {
            get { return WrappedEmployee.BaseSalary; }
            set { WrappedEmployee.BaseSalary = value; }
        }

        /// <inheritdoc />
        public sealed override IBankService BankService
        {
            get { return WrappedEmployee.BankService; }
            set { WrappedEmployee.BankService = value; }
        }
    }

    /// <summary>Добавляет знание английского на уровне Intermediate.</summary>
    public sealed class IntermediateEnglishCertificate : EmployeeDecorator
    {
        /// <summary>Наименование сертификата, если указано.</summary>
        public string ExaminationTitle { get; }

        /// <summary>Дата сертификата, если указана.</summary>
        public DateTime? CertificateDate { get; }

        /// <summary>Год сертификата, вычисленный из указанной даты.</summary>
        public int? YearOfCertificate
        {
            get { return CertificateDate?.Year; }
        }

        /// <summary>Добавляет уровень языка и необязательные сведения о сертификате.</summary>
        public IntermediateEnglishCertificate(
            Employee employee, string examinationTitle = "", DateTime? certificateDate = null)
            : base(employee)
        {
            if (certificateDate.HasValue && certificateDate.Value.Date > DateTime.Today)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(certificateDate), "Дата сертификата не может быть в будущем.");
            }

            ExaminationTitle = (examinationTitle ?? "").Trim(); // Пустая строка — нет сведений.
            CertificateDate = certificateDate;
        }

        /// <inheritdoc />
        public override string GetInfo()
        {
            // Сначала получаем должность и все ранее добавленные характеристики.
            string info = WrappedEmployee.GetInfo() + "; английский: Intermediate";

            if (ExaminationTitle.Length > 0)
            {
                info += ", сертификат: " + ExaminationTitle;
            }

            if (CertificateDate.HasValue)
            {
                info += ", дата: " + CertificateDate.Value.ToString("dd.MM.yyyy");
            }

            return info; // Возвращаем дополненную строку.
        }
    }

    /// <summary>Добавляет учёную степень к описанию сотрудника.</summary>
    public sealed class AcademicDegree : EmployeeDecorator
    {
        /// <summary>Область науки, если указана.</summary>
        public string ScienceArea { get; }

        /// <summary>Тема диссертации, если указана.</summary>
        public string DissertationTitle { get; }

        /// <summary>Год защиты, если указан.</summary>
        public int? Year { get; }

        /// <summary>Добавляет степень и необязательные сведения о защите.</summary>
        public AcademicDegree(
            Employee employee, string scienceArea = "", string dissertationTitle = "", int? year = null)
            : base(employee)
        {
            if (year.HasValue && (year.Value < 1 || year.Value > DateTime.Today.Year))
            {
                throw new ArgumentOutOfRangeException(nameof(year), "Недопустимый год защиты.");
            }

            ScienceArea = (scienceArea ?? "").Trim();
            DissertationTitle = (dissertationTitle ?? "").Trim();
            Year = year;
        }

        /// <inheritdoc />
        public override string GetInfo()
        {
            string info = WrappedEmployee.GetInfo() + "; есть учёная степень";

            if (ScienceArea.Length > 0)
            {
                info += ", область: " + ScienceArea;
            }

            if (DissertationTitle.Length > 0)
            {
                info += ", тема: " + DissertationTitle;
            }

            if (Year.HasValue)
            {
                info += ", год защиты: " + Year.Value;
            }

            return info;
        }
    }
}