using System.ComponentModel.DataAnnotations.Schema;

namespace DataLayer.entities
{
    [Table("person")]
    public class PersonEntity
    {
        public int id { get; set; }
        public string name { get; set; }
        public int age { get; set; }

        public override string ToString()
        {
            return $"[{id}] {name} ({age})";
        }
    }
}
