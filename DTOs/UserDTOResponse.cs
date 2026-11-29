using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record UserDTOResponse(int Id, string Email, string FirstName, string LastName);

}
