using System.ComponentModel.DataAnnotations;

namespace ControllerActionAndValidation.Attributes
{
    public class DecimalRangeAttribute : ValidationAttribute
    {
        private readonly decimal _min;
        private readonly decimal _max;

        public DecimalRangeAttribute(double min, double max)
        {
            _min = (decimal)min;
            _max = (decimal)max;
        }

        public override bool IsValid(object? value)
        {
            if (value == null) return false; // Required
            decimal price = (decimal)value;
            return price >= _min && price <= _max;
        }
    }

}
