using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ObjectOrientedPratics.Services;

namespace ObjectOrientedPratics.Model
{
    public class Customer
    {
        private int _idCounter = 0;

        readonly int _id;
        private string _fullname;
        private string _address;
        ValueValidator validator = new ValueValidator();
        public string Address
        {
            get => _address;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("адресс не может быть пустым");
                }
                ValueValidator validator = new ValueValidator();
                _address = value;
            }
        }
        public int Id
        {
            get => _id;
        }
        public string FullName
        {
            get => _fullname;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("фио не может быть пустым");
                }
                validator.AssertStringOnLength(value, 200, "FullName");
                _fullname = value;
            }
        }

        public Customer(string fullname, string address)
        {
            _id = IdGenerate.GetNextId();

            FullName = fullname;
            Address = address;
        }
        public override string ToString()
        {
            return FullName;
        }
    }
}
