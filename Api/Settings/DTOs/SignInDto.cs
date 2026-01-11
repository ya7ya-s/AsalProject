using System.ComponentModel.DataAnnotations;
namespace Api.Settings.DTOs
{
    public class SignInDto
    {
        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}