using EmployeeLab6.Application;

namespace EmployeeLab6.ConsoleApp
{
    internal static class Program
    {
        private static void Main()
        {
            IEmployeeCatalog catalog = CatalogFactory.CreateDefault();
            ConsoleMenu menu = new ConsoleMenu(catalog);
            menu.Run();
        }
    }
}