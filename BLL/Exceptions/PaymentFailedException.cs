using System;

namespace BLL.Exceptions
{
    public sealed class PaymentFailedException : Exception
    {
        public PaymentFailedException(string message) : base(message) { }
    }
}
