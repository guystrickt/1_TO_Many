using ConsoleApp14;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ConsoleApp14.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        public List<Contact> Contacts { get; set; } = new();
    }
}
