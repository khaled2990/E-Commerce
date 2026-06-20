using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reverce
{
    internal interface IType
    {
        public  int Count { get; set; }

     
        public  void Add();
        public  void Clear()
        {
            Count = 0;
        }
    }
}
