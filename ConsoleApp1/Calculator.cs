using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Calculator
    {
        public double y;
        public double x;
        public double operation (char op)
        {
           if(op == '+')
            {
                return Add();
            }
            else if (op == '-')
            {
                return Subtract();
            }
            else if (op == '*')
            {
                return Multiply();
            }
            else if (op == '/')
            {
                return Divide();
            }
            else
            {
                throw new InvalidOperationException("Invalid operation");
            }

            
        }
        public double rec;
        public double Add()
        {
            return x + y;
        }

        public double Subtract()
        {
            return x - y;
        }

        public double Multiply()
        {
            return x * y;
        }

        public double Divide()
        {
            if (y == 0) throw new DivideByZeroException("Cannot divide by zero");
            return x / y;
        }
    }
}
