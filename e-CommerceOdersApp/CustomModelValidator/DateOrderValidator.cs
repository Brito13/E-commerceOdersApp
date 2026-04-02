using e_CommerceOdersApp.Models;
using System.ComponentModel.DataAnnotations;

namespace e_CommerceOdersApp.CustomModelValidator
{
    public class DateOrderValidator : ValidationAttribute
    {
        private DateTime? _minimunDate;
        public DateOrderValidator(int year,int month,int day)
        {

            this._minimunDate = new DateTime(year,month,day);
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            
            if (value != null)
            {
                DateTime orderDate = (DateTime)value;
                if (_minimunDate >= orderDate)
                {
                    if (ErrorMessage != null )
                    {
                        return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
                    }
                    return new ValidationResult(string.Format("The order date can not be less than ", _minimunDate));
                }
            }
            else
            {
               return ValidationResult.Success;
            }
            return null;
        }
    }
}