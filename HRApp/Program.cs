using HRLib;
using System.Threading.Channels;
namespace HRApp
{
    internal class Program
    {
        #region Git Demo
        //Comment section
        #endregion
        static void Main(string[] args)
        {
            try
            {
                ConfirmEmployee employee1 = new ConfirmEmployee();
                Console.WriteLine(employee1.ToString());

                ConfirmEmployee employee2 = new ConfirmEmployee("Ajith Agarkar", "Mumbai", 60000, "Manager");
                Console.WriteLine(employee2.ToString());


                Trainee trainee1 = new Trainee();
                Console.WriteLine(trainee1.ToString());

                Trainee trainee2 = new Trainee("Maniac", "Delhi", 20, 1000);
                Console.WriteLine(trainee2.ToString());

                ConfirmEmployee empInvalid = new ConfirmEmployee("Dhanu", "ABC", 4000, "Intern");
            }
            catch (InvalidBasicSalaryExceptionHandling ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
