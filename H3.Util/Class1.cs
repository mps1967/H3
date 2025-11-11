using H3.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace H3.Util
{
    public class Class1 : Interface1
    {
        private int m_ = 0;
        public Class1()
        {
            Console.WriteLine("Class1 constructor");
            ++m_;
            InterfaceMethod();
            ++m_;
            Console.WriteLine("Class1", m_);
        }
        public virtual void  InterfaceMethod()
        {
            Console.WriteLine("Class1.InterfaceMethod");
            ++m_;
        }
    }
    public class Class2 : Class1
    {
        private int mm_ = 0;
        public Class2() : base()
        {
            ++mm_;
            Console.WriteLine("Class2 constructor");
            InterfaceMethod();
            Console.WriteLine("Class2", mm_);
        }
        public override void InterfaceMethod()
        {
            Console.WriteLine("Class2.InterfaceMethod");
            ++mm_;
        }
    }
}
