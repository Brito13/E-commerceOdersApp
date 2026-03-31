using e_CommerceOdersApp.CustomModelValidator;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace e_CommerceOdersApp.Models
{
    public class Order
    {
       [BindNever]
       [Required]
       public int? OderNo { get; set; }
        [Required]
       [DateOrderValidator(2000,01,01)]
       public DateTime? OrderDate { get; set; }
        [Required]
       public double? InvoicePrice { get; set; }
        [Required]
       public List<Product> Products { get; set; }
    }
}