using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTOs
{
    public record UserResponseDTO(int Id, string Email, string FirstName, string LastName, string Password);
    public record UserRequestDTO([EmailAddress, Required] string Email, [Required] string FirstName, [Required] string LastName, [Required] string Password);
}
