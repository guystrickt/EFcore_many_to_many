using System.ComponentModel.DataAnnotations;

namespace EfCoreExample.Models
{
    public class ContactTag
    {
        public int ContactId { get; set; }
        public Contact? Contact { get; set; }

        public int TagId { get; set; }
        public Tag? Tag { get; set; }
    }
}
