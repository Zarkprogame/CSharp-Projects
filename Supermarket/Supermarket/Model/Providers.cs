using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supermarket.Model
{
    internal class Providers
    {
        public int? Nit { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Number { get; set; }
        public Providers(int? nit, string name, string address, string number) { 
            Nit = nit;
            Name = name;
            Address = address;
            Number = number;
        }
    }
}
