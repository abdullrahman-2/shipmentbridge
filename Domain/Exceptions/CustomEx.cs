using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace DataACessing.Exceptions
{
    public class CustomEx : Exception
    {
        public CustomEx(string message,Exception exception,ILogger logger) {

            logger.LogError($"the Exception is {exception} and the coustme exception is {message}");
        
        }
    }
}  
