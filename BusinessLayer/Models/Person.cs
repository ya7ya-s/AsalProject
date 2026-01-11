using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessLayer.Models
{
    public class Person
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
