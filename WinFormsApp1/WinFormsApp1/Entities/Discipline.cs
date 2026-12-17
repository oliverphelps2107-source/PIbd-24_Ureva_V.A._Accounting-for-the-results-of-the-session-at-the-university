using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Entities
{
    public class Discipline
    {
        [Key]
        public int Id { get; internal set; }

        [Required]
        [Column("Name")]
        public string Name { get; internal set; } = string.Empty;

        [Required]
        [Column("Teacher")]
        public string Teacher { get; internal set; } = string.Empty;

        public Discipline() { }

        public static Discipline CreateEntity(int id, string name, string teacher)
        {
            return new Discipline
            {
                Id = id,
                Name = name ?? string.Empty,
                Teacher = teacher ?? string.Empty
            };
        }

        public override string ToString() => Name;
    }
}