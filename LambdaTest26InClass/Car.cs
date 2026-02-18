using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LambdaTest26InClass
{
    public class Car
    {
        public string Regnr { get; set; }
        public int Year { get; set; }
        public int Price { get; set; }

        public Car(string regNr, int year, int price)
        {
            Regnr = regNr;
            Year = year;
            Price = price;
        }

        public override string ToString()
        {
            return $"Regnr {Regnr} Year {Year} Price {Price}";
        }
    }
}
