using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record ProductDTO(int Id, string ProductName, string CategoryName, double Price, string Description, string ImageName);
}
