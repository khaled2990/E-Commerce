using Demo01.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
[assembly:InternalsVisibleTo("")]
namespace Reverce
{
    //[PrimaryKay(nameof(X),nameof(Y))]
    public  class TypeA
    {
        public int X {  get; set; }
        public int Y { get; set; }
        public TypeA()
        {
            X= 10;
            var d = File.ReadAllText("");
            var json = JsonSerializer.Deserialize<List<TypeA>>(d);
            //reference
        }
       internal TypeB  TypeB { get; set; }

    }
}
