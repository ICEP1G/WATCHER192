using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Agent.Exceptions
{
    public class PasswordInvalidException : Exception
    {
        public PasswordInvalidException() { }

        public PasswordInvalidException(string message) : base(message)
        {

        }
    }
}
