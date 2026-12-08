using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.CartItem
{
    public class CreateUpdateCartDto
    {
        public int Quantity { get; set; }
        public int UserId  { get; set; }
    }
}

