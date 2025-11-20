using MMABooksProps;
using System;
using System.Collections.Generic;
using System.Text;

namespace MMABooksBusiness
{
    public class Customer
    {


        public Customer() : base() { }

        public Customer(int key) : base(key) { }

        private Customer(CustomerProps) : base(props) { }
    }
}
