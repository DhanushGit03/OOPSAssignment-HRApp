using System;
using System.Collections.Generic;
using System.Text;

namespace HRLib
{
    //ConfirmEmployee class derived from Employee class
    public class ConfirmEmployee : Employee
    {
        public sealed override double CalculateSalary()
        {
            double hra, conv, pf;

            if (Basic >= 30000)
            {
                hra = 0.30 * Basic;
                conv = 0.30 * Basic;
                pf = 0.10 * Basic;
            }
            else if (Basic >= 20000)
            {
                hra = 0.20 * Basic;
                conv = 0.20 * Basic;
                pf = 0.10 * Basic;
            }
            else
            {
                hra = 0.10 * Basic;
                conv = 0.10 * Basic;
                pf = 0.10 * Basic;
            }

            double netSalary = Basic + hra + conv - pf;
            return netSalary;
        }
        private double basic;

        public double Basic
        {
            get { return basic; }
            //we can also set the throw error in here by cheking the value of basic in here by set value
            set { basic = value; }
        }
        private string designation;

        public string Designation
        {
            get { return designation; }
            set { designation = value; }
        }
        public ConfirmEmployee() : base()
        {
            Basic = 50000;
            Designation = "Software Engineer";
        }
        public ConfirmEmployee(string name, string address, double basic, string designation) : base(name, address)
        {
            if (basic < 5000)
            {
                throw new InvalidBasicSalaryExceptionHandling("Basic salary cannot be less than 5000 for Confirm Employee");
            }
            Basic = basic;
            Designation = designation;
        }
        public override string ToString()
        {
            return base.ToString() + $", Designation: {Designation}, Basic Salary: {Basic}, Net Salary: {CalculateSalary()}";
        }
    }
}
