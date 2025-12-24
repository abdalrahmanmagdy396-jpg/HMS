using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hotel_Management_System
{
    public class Person
    {
        private string _FullName;
        private string _Address;
        private string _Phone;
        private int _Age;

        protected string Address
        {
            get => _Address;
            set
            {
                _Address = value;
            }
        }
        protected int Age
        {
            get => _Age;
            set
            {
                _Age = value;
            }
        }
        protected string FullName
        {
            get => _FullName;
            set
            {
                _FullName = value;
            }
        }
        protected string Phone
        {
            get => _Phone;
            set
            {
                _Phone = value;
            }
        }
    }
}