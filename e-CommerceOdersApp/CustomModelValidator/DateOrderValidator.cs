using System.ComponentModel.DataAnnotations;

namespace e_CommerceOdersApp.CustomModelValidator
{
    public class DateOrderValidator : ValidationAttribute
    {
        private DateOnly? _minimunDate;
        public DateOrderValidator(int year,int month,int day)
        {

            this._minimunDate = new DateOnly(year,month,day);
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            
            if (value != null)
            {
                DateOnly oderDate = (DateOnly)value;
                if (_minimunDate >= oderDate)
                {
                    if (ErrorMessage != null )
                    {
                        return new ValidationResult(string.Format("The order date can not be grether than ", _minimunDate));
                    }
                    return new ValidationResult(ErrorMessage);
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