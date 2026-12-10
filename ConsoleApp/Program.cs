using EmployeeLab6.Application;
namespace EmployeeLab6.ConsoleApp {
    /// <summary>
    /// Содержит точку входа и собирает зависимости консольного приложения.
    /// </summary>
    internal static class Program {
        /// <summary>
        /// Создаёт каталог и меню, затем запускает цикл обработки команд.
        /// </summary>
        private static void Main() {
            // Точка сборки: создаём каталог и передаём его консольному интерфейсу.
            var menu = new ConsoleMenu(new EmployeeCatalog());
            menu.Run();
        }
    }
}
