using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class UserModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nombre requerido")]
        [StringLength(80, ErrorMessage = "Name cannot exced 80 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email id required")]
        [EmailAddress(ErrorMessage = "Invalid Email")]
        public string Email { get; set; } = string.Empty;
    }
}
