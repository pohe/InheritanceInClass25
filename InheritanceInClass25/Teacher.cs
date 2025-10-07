using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceInClass25
{
    public class Teacher:Employee
    {
      
        public string Subject { get; set; }

        public Teacher(string name, string address, string subject):base(name, address)
        {
            Subject = subject; 
        }

        public override int CalculateSalary()
        {
            return base.CalculateSalary() - 5000;
        }

        public override void PrintAllInfo()
        {
            Console.WriteLine($"Subject {Subject } navn {Name} adr {Address} ");
        }
    }
}
