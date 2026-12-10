using System;

namespace EmployeeLab6.Domain
{
    /// <summary>
    /// Базовый абстрактный декоратор описания сотрудника.
    /// Позволяет динамически дополнять строку <see cref="GetInfo"/> без изменения типа самого сотрудника.
    /// </summary>
    public abstract class EmployeeDecorator : IEmployeeInfo
    {
        private readonly IEmployeeInfo _inner;
        private readonly string _featureKey;

        internal IEmployeeInfo InnerInfo
        {
            get { return _inner; }
        }

        /// <summary>
        /// Инициализирует базовый декоратор ссылкой на предыдущий компонент описания и ключом характеристики.
        /// </summary>
        /// <param name="inner">Оборачиваемый компонент описания (должность или предыдущий декоратор).</param>
        /// <param name="featureKey">Текстовый ключ добавляемой характеристики.</param>
        /// <exception cref="System.ArgumentNullException">
        /// Выбрасывается, если параметр <paramref name="inner"/> равен <c>null</c>.
        /// </exception>
        /// <exception cref="System.ArgumentException">
        /// Выбрасывается, если ключ характеристики пуст или состоит только из пробелов.
        /// </exception>
        protected EmployeeDecorator(IEmployeeInfo inner, string featureKey)
        {
            if (inner == null)
            {
                throw new ArgumentNullException(nameof(inner));
            }

            if (string.IsNullOrWhiteSpace(featureKey))
            {
                throw new ArgumentException("Ключ характеристики не может быть пустым.", nameof(featureKey));
            }

            _inner = inner;
            _featureKey = featureKey.Trim();
        }

        /// <summary>
        /// Получает текстовый ключ текущей характеристики.
        /// </summary>
        /// <value>Строковый идентификатор характеристики.</value>
        public string FeatureKey
        {
            get { return _featureKey; }
        }

        /// <summary>
        /// Возвращает описание предыдущего компонента, дополненное сведениями текущего декоратора.
        /// </summary>
        /// <returns>Полная строка описания с учётом всех вложенных декораторов.</returns>
        public virtual string GetInfo()
        {
            return _inner.GetInfo() + "; " + GetDetails();
        }

        /// <summary>
        /// Проверяет наличие характеристики с указанным ключом в текущем или вложенных декораторах.
        /// </summary>
        /// <param name="featureKey">Текстовый ключ искомой характеристики.</param>
        /// <returns>
        /// Возвращает <c>true</c>, если характеристика найдена в цепочке; иначе — <c>false</c>.
        /// </returns>
        public virtual bool HasFeature(string featureKey)
        {
            if (string.IsNullOrWhiteSpace(featureKey))
            {
                return false;
            }

            if (string.Equals(_featureKey, featureKey.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return _inner.HasFeature(featureKey);
        }

        /// <summary>
        /// Формирует текстовое описание только той характеристики, за которую отвечает конкретный декоратор.
        /// </summary>
        /// <returns>Фрагмент строки описания для добавления к базовой информации.</returns>
        protected abstract string GetDetails();
    }
}