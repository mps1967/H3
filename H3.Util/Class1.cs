using H3.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace H3.Util
{
    public class Base1 : Interface1
    {
        private int m_ = 0;
        public Base1()
        {
            Console.WriteLine("Base1 constructor");
            ++m_;
            InterfaceMethod();
            ++m_;
            Console.WriteLine($"Base1 { m_}");
        }
        public virtual void  InterfaceMethod()
        {
            Console.WriteLine("Base1.InterfaceMethod");
            ++m_;
        }
    }
    public class  Derived1: Base1
    {
        private int mm_ = 0;
        public Derived1() : base()
        {
            ++mm_;
            Console.WriteLine("Derived1 constructor");
            InterfaceMethod();
            ++mm_;
            Console.WriteLine($"Derived1 {mm_}");
        }
        public override void InterfaceMethod()
        {
            Console.WriteLine("Derived1.InterfaceMethod");
            ++mm_;
        }
    }
}
