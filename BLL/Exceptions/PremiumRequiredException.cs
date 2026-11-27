using System;

namespace BLL.Exceptions
{
    public sealed class PremiumRequiredException : Exception
    {
        public PremiumRequiredException(string message) : base(message) { }
    }
}
