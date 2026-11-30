using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record OrderItemDTORequest(int ProductId, int Quentity);
    public record OrderItemDTOResponse(string ProductName, int Quentity);
}
