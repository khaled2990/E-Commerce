using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reverce
{
    internal class TypeB:ICloneable
    {
        public int X { get; set; }
        public int Y { get; set; }

        public object Clone() => new TypeB
        {
            X = X,
            Y = Y
        };
    }
}
