using e_CommerceOdersApp.CustomModelValidator;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace e_CommerceOdersApp.Models
{
    public class Order
    {
       [BindNever]
       [Required]
       public int? OderNo { get; set; } = Random.Shared.Next();

        [Required]
        [Display(Name = "Order Date")]
        [DateOrderValidator(2000, 01, 01, ErrorMessage = "{0} Can not be less than")]
        //[BindNever]
        public DateTime OrderDate { get; set; } /*= DateOnly.FromDateTime(DateTime.Now);*/

        [Required]
        [Range(0, double.MaxValue,ErrorMessage = "The price should be greater than 0")]
       public decimal InvoicePrice { get; set; }

        [Required]
       public List<Product> Products { get; set; }
    }
}