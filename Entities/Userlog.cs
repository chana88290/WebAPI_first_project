using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Userlog
    {
        [EmailAddress]
        //In C#, properties are written in PascalCase: Email. If the data file stores the current names and you rename them, set PropertyNameCaseInsensitive = true in the JsonSerializerOptions, so the existing file still loads
        public string l_email { get; set; }
        [Required]
        public string l_password { get; set; }
    }
}
