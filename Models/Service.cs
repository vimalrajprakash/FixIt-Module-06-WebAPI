
using System.ComponentModel.DataAnnotations;

namespace FixIt.Module6.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;
    }
}
