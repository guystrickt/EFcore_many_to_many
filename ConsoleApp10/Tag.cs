
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    namespace EfCoreExample.Models
    {
        public class Tag
        {
            [Key]
            public int Id { get; set; }

            [Required]
            [MaxLength(80)]
            public string Name { get; set; }

            public List<ContactTag> ContactTags { get; set; } = new();
        }
    }


