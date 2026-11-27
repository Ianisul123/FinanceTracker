using System;

namespace BLL.Exceptions
{
    public sealed class AdminForbiddenException : Exception
    {
        public AdminForbiddenException(string message) : base(message) { }
    }
}
