using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reverce
{
    public partial  class Point
    {
        static Point()
        {
            Console.WriteLine("hello");
            X = 10;
        }
        public static  partial void print();

        public static  int X=10;

    }
}
