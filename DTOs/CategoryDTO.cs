using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    //The DTOs of this file have no validation attribute (recommended: [Required], [StringLength], [Range], [EmailAddress])
    public record CategoryDTO(int Id, string CategoryName);
}
