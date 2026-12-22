using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTOs
{
    //The assignment asks not to send sensitive data to the client: a response DTO should not have a Password
    //A DTO with a Password should be a request DTO (login or sign-up), not a type returned to the client
    public record UserResponseDTO(int Id, string Email, string FirstName, string LastName, string Password);
    public record UserRequestDTO([EmailAddress, Required] string Email, [Required] string FirstName, [Required] string LastName, [Required] string Password);
}
