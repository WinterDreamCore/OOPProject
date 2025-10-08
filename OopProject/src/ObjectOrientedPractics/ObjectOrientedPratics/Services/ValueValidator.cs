using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ObjectOrientedPratics.Services
{
    public class ValueValidator
    {
        public void AssertStringOnLength(string value, int maxLength, string propertyName)
        {
            if (value.Length > maxLength)
            {
                throw new ArgumentException(propertyName + " должен быть меньше" + maxLength + "символов");
            }
        }
    }
}
