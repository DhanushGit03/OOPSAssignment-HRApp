using System;
using System.Collections.Generic;
using System.Text;

namespace HRLib
{
    //Trainee class derived from Employee class
    public class Trainee : Employee
    {
        private int noOfDays;

        public int NoOfDays
        {
            get { return noOfDays; }
            set { noOfDays = value; }
        }
        private double ratePerDay;

        public double RatePerDay
        {
            get { return ratePerDay; }
            set { ratePerDay = value; }
        }
        public Trainee() : base()
        {
            NoOfDays = 22;
            RatePerDay = 500;
        }
        public Trainee(string name, string address, int noOfDays, double ratePerDay) : base(name, address)
        {
            NoOfDays = noOfDays;
            RatePerDay = ratePerDay;
        }


        public sealed override double CalculateSalary()
        {
            return NoOfDays * RatePerDay;
        }
        public override string ToString()
        {
            return base.ToString() + $", No of Days: {NoOfDays}, Rate per Day: {RatePerDay}, Salary: {CalculateSalary()}";
        }
    }
}
