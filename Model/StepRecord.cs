using System.ComponentModel.DataAnnotations.Schema;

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
