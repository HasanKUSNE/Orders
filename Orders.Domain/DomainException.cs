using System;
using System.Collections.Generic;
using System.Text;

namespace Orders.Domain
{
    public sealed class DomainException : Exception
    {
        public DomainException(string message) : base(message)
        {
        }
    }
}
