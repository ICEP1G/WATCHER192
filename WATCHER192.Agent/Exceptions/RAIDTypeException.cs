using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WATCHER192.Agent.Exceptions
{
    public class RAIDTypeException : Exception
    {
        public RAIDTypeException() { }

        public RAIDTypeException(string message) : base(message)
        {

        }
    }

}
