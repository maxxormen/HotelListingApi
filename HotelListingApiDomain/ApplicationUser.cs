using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace HotelListingApiDomain.Data;

public class ApplicationUser : IdentityUser
{
    public string FirstName {get; set;} = string.Empty;
    public string LastName {get; set;} = string.Empty;

    [NotMapped]
    public string FullName => $"{FirstName} {LastName}";
}

public class ApplicationRole : IdentityRole
{
    
}