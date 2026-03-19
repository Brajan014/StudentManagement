using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models
{
    public class StudentForCreating
    {
        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Range(18, 60)]
        public int Age { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}