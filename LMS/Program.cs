using LearningManagementSystem.Users;

namespace LearningManagementSystem.LMS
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
            Data.students.Add(new Students(firstName: "Brandon", lastname: "Sanderson", gpaValue: 4));
            Data.students.Add(new Students(firstName: "Juan", lastname: "Lopez", gpaValue: 3.2));

            Data.admins.Add(new Admin(firstName: "Teacher", lastname: "Admin"));


            Application.Run(new LMSLoginPage());
        }
    }
}