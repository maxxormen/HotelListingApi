using System.ComponentModel.DataAnnotations;

namespace HotelListingApiApplication.DTOs.Auth;

public class LoginUserDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;
}