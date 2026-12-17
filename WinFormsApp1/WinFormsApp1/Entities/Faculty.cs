using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Entities
{
    public class Faculty
    {
        [Key]
        public int Id { get; internal set; }

        [Required]
        [Column("Name")]
        public string Name { get; internal set; } = string.Empty;

        public Faculty() { }

        public static Faculty CreateEntity(int id, string name)
        {
            return new Faculty
            {
                Id = id,
                Name = name ?? string.Empty
            };
        }

        public override string ToString() => Name;
    }
}