using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace ChatSense.Infrastructure.Persistence.Models
{
    public class CartModel
    {

        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        public List<CartItemModel> Items = new();
    }
}