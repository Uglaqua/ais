using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public interface IDomainObject
    {
        int Id { get; set; }
    }

    public class StepRecord : IDomainObject
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }
        public string Date { get; set; }
        public int Steps { get; set; }
        public double Distance { get; set; }
        public double Calories { get; set; }
    }
}