using System;
using System.Collections.Generic;
using System.Text;

namespace CarsApp
{
    public class CarResult
    {
       public List<CarResultRow> Rows { get; set; } = new List<CarResultRow>();
       public int CountOfAllRecords { get; set; }
    }

    public class CarResultRow
    {
        public required string Name { get; set; }

        public double Price { get; set; }

        public double PriceInclVat { get; set; }
    }
}
