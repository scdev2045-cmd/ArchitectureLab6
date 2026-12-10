using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EmployeeLab6.Application
{
    /// <summary>
    /// Определяет контракт слоя приложения для управления списком сотрудников из пользовательского интерфейса.
    /// Изолирует слой представления от доменных классов.
    /// </summary>
    public interface IEmployeeCatalog
    {
        /// <summary>
        /// Получает текущее количество сотрудников в каталоге.
        /// </summary>
        /// <value>Количество записей в каталоге.</value>
        int Count { get; }

        /// <summary>
        /// Возвращает список названий всех доступных должностей.
        /// </summary>
        /// <returns>Список строковых названий должностей в порядке их регистрации.</returns>
        List<string> GetPositionNames();

        /// <summary>
        /// Возвращает список названий всех доступных банковских сервисов.
        /// </summary>
        /// <returns>Список строковых названий банков в порядке их регистрации.</returns>
        List<string> GetBankNames();

        /// <summary>
        /// Проверяет, допустимо ли указанное значение базовой зарплаты.
        /// </summary>
        /// <param name="salary">Проверяемая сумма зарплаты.</param>
        /// <returns>
        /// Возвращает <c>true</c>, если значение допустимо; иначе — <c>false</c>.
        /// </returns>
        bool IsSalaryValid(double salary);

        /// <summary>
        /// Создаёт и добавляет в каталог нового сотрудника по выбранным индексам должности и банка.
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="positionIndex">Индекс должности из списка <see cref="GetPositionNames"/>.</param>
        /// <param name="salary">Базовая месячная зарплата.</param>
        /// <param name="bankIndex">Индекс банка из списка <see cref="GetBankNames"/>.</param>
        void AddEmployee(string name, int positionIndex, double salary, int bankIndex);

        /// <summary>
        /// Формирует неизменяемый снимок данных выбранного сотрудника.
        /// </summary>
        /// <param name="index">Индекс сотрудника в каталоге (с нуля).</param>
        /// <returns>DTO-объект <see cref="EmployeeRow"/> с актуальными данными.</returns>
        EmployeeRow Read(int index);

        /// <summary>
        /// Проверяет, добавлено ли выбранному сотруднику знание английского языка уровня Intermediate.
        /// </summary>
        /// <param name="index">Индекс сотрудника в каталоге (с нуля).</param>
        /// <returns>
        /// Возвращает <c>true</c>, если характеристика уже добавлена; иначе — <c>false</c>.
        /// </returns>
        bool HasEnglish(int index);

        /// <summary>
        /// Добавляет выбранному сотруднику характеристику знания английского языка уровня Intermediate.
        /// </summary>
        /// <param name="index">Индекс сотрудника в каталоге (с нуля).</param>
        /// <param name="title">Необязательное наименование сертификата.</param>
        /// <param name="date">Необязательная дата выдачи сертификата.</param>
        void AddEnglish(int index, string title, DateTime? date);

        /// <summary>
        /// Добавляет выбранному сотруднику характеристику учёной степени.
        /// </summary>
        /// <param name="index">Индекс сотрудника в каталоге (с нуля).</param>
        /// <param name="area">Необязательная область наук.</param>
        /// <param name="title">Необязательная тема диссертации.</param>
        /// <param name="year">Необязательный год защиты диссертации.</param>
        void AddDegree(int index, string area, string title, int? year);

        /// <summary>
        /// Назначает выбранному сотруднику новую банковскую стратегию расчёта зарплаты.
        /// </summary>
        /// <param name="index">Индекс сотрудника в каталоге (с нуля).</param>
        /// <param name="bankIndex">Индекс нового банка из списка <see cref="GetBankNames"/>.</param>
        void ChangeBank(int index, int bankIndex);
    }
}