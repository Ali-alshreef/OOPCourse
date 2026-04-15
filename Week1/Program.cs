using Week1.Froms;

namespace Week1
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new FormEvents());
        }
    }

    public enum DaysOfWeek
    {
        satarday =10,
        sunday=20,
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
    }
}