using System;

namespace BLL.Exceptions
{
    public sealed class UnauthorizedRoleChangeException : Exception
    {
        public UnauthorizedRoleChangeException(string message) : base(message) { }
    }
}
