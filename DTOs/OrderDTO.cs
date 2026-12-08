using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record OrderResponseDTO(int Id, DateOnly OrderDate, double OrderSum, int UserId, ICollection<OrderItemResponseDTO> OrderItems);
    public record OrderRequestDTO(DateOnly OrderDate, double OrderSum, int UserId, ICollection<OrderItemRequestDTO> OrderItems);
}
