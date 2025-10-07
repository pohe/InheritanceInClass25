using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceInClass25
{
    public class Secretary:Employee
    {
        

        public int TypingSpeed { get; set; }

        public Secretary(string name, string address, int typingSpeed) : base(name, address)
        {
            TypingSpeed = typingSpeed;
        }

        public override int CalculateSalary()
        {
            return 32000;
        }
    }
}
