using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasportSD
{
    //Сосуд
    class Vessel
    {
        public int Id { get; set; }
        public string DrawingNumber { get; set; }
        public string Location { get; set; }
        public decimal Pressure { get; set; }
        public string Mediun { get; set; }
    }
}
