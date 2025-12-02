using Task_4.Task4Solutions;

namespace Task_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // I am calling my LINQ methods from a separate class
            // to keep the project clean and structured.

            LinqTasks.SelectAndProject();
            LinqTasks.FilterPremiumBooks();
            LinqTasks.SortStudents();
        }
    }
}
