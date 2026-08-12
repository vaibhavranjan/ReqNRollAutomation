using System;
using System.Collections.Generic;
using System.Text;

namespace ReqNRollAutomation.Framework.Exceptions
{
    public class FrameworkException : Exception
    {
        public FrameworkException(string message)
            : base(message)
        {
        }

        public FrameworkException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
