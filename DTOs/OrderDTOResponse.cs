using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record OrderDTOResponse(int Id, int UserId, DateTime Date, decimal TotalSum, ICollection<string> OrderItems);

}
