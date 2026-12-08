using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record OrderItemResponseDTO(int Id, string ProductName);
    public record OrderItemRequestDTO(int ProductId, int OrderId);
}
