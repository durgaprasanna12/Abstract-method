using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_method
{
    class AbsChild: Absparent
    {
        public override void Mul(int x, int y)
        {
            Console.WriteLine("The mul is: " + (x * y));
        }
        public override void Div(int x, int y)
        {
            Console.WriteLine("The div is: " + (x / y));
        }
        static void Main(string[] args)
        {
            AbsChild obj = new AbsChild();
            Absparent obj1 = obj;
            obj1.Add(10, 20);
            obj1.Sub(20, 10);
            obj1.Mul(10, 20);
            obj1.Div(20, 10);
        }
    }
}
