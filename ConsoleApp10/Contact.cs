using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfCoreExample.Models
{
    public class Contact
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }

        [MaxLength(150)]
        public string? Email { get; set; }

        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }

        public List<ContactTag> ContactTags { get; set; } = new();
    }
}
