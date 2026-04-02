using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace e_CommerceOdersApp.Models
{
    public class Product
    {
        [BindNever]
        public Guid ProductId { get; set; } = Guid.NewGuid();

        [Range(0,double.MaxValue, ErrorMessage = "The price should be greater than 0")]
       public decimal Price { get; set; }

        [Range(1,int.MaxValue,ErrorMessage = "You should buy a least one of this item ")]
       public int Quantity { get; set; }
    }
}