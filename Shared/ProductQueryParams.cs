using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class ProductQueryParams
    {
       public int? BrandId { get; set; }
       public int? TypeId { get; set; }
       public ProductSortingOption sortingOption { get; set; }

       public string? SearchValue { get; set; }


        private int Defualt;
        const int MaxSize = 10;
        public int PageSize
        {
            get { return Defualt; }
            set { Defualt = (value>=MaxSize? MaxSize:value); }
        }

      

        public int PageIndex { get; set; } = 1;
    }
}
