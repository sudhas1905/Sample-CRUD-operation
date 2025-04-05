using System.ComponentModel.DataAnnotations;

namespace WebApplicationCred.Models
{
    public class Setfield
    {

        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(20)]
        public string? Name { get; set; }
        [Required]
        [EmailAddress]
        public string? Email { get; set; }
        [Required]
        [Phone]
        public string? Phone { get; set; }

    }
}
