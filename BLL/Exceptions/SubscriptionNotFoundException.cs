using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Exceptions
{
    public sealed class SubscriptionNotFoundException : Exception
    {
        public SubscriptionNotFoundException(string message) : base(message) { }
    }
}
