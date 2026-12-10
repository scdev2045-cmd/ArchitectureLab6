using System;

namespace EmployeeLab6.Domain
{
    internal class PositionInfo : IEmployeeInfo
    {
        private readonly string _title;

        internal PositionInfo(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Название должности не может быть пустым.", nameof(title));
            }

            _title = title.Trim();
        }

        public string GetInfo()
        {
            return _title;
        }

        public bool HasFeature(string featureKey)
        {
            return false;
        }
    }
}