using System;
using System.ComponentModel.DataAnnotations;

namespace ModelsMH.ValidationArtibutes
{
    public class IsraeliIdAttribute : ValidationAttribute
    {
        public IsraeliIdAttribute()
        {
            ErrorMessage = "Invalid Israeli ID number.";
        }

        public override bool IsValid(object value)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return true;
            }

            string id = value.ToString().Trim().PadLeft(9, '0');

            if (id.Length != 9)
            {
                return false;
            }

            int sum = 0;

            for (int i = 0; i < 9; i++)
            {
                if (!char.IsDigit(id[i]))
                {
                    return false;
                }

                int digit = id[i] - '0';
                int weight = (i % 2) + 1;
                int product = digit * weight;

                sum += product > 9 ? product - 9 : product;
            }

            return sum % 10 == 0;
        }
    }
}