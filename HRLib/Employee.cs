namespace HRLib
{
    public abstract class Employee
    {
        // 1. Static field to keep track of the count across all objects
        private static int count = 1000;

        // 2. Read-only property for the unique ID
        public int EmpNo { get; private set; }

        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        private string address;
        public string Address
        {
            get { return address; }
            set { address = value; }
        }

        public Employee()
        {
            EmpNo = ++count;
            Name = "Dhanush Gosala";
            Address = "Hyderabad, India";
        }
        public Employee(string name, string address)
        {
            EmpNo = ++count; // Increment and assign
            Name = name;
            Address = address;
        }

        public abstract double CalculateSalary();
        public override string ToString()
        {
            return $"EmpNo: {EmpNo}, Name: {Name}, Address: {Address}";
        }
    }
}
