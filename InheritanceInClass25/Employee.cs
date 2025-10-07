using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceInClass25
{
    public abstract class Employee
    {
        public string Name { get; set; }
        public string Address { get; set; }

        public Employee(string name, string address)
        {
            Name = name;
            Address = address;
        }

        public virtual int CalculateSalary()
        {
            return 30000;
        }

        public abstract void PrintAllInfo();

    }
}
