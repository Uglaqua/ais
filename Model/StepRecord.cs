using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class StepRecord
    {
        public int Id { get; set; }
        public string Date { get; set; }
        public int Steps { get; set; }
        public double Distance { get; set; }
        public double Calories { get; set; }
    }
}