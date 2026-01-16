using System;
using System.Collections.Generic;
using System.Text;

namespace HRLib
{
    public class InvalidBasicSalaryExceptionHandling : Exception
    {
        public InvalidBasicSalaryExceptionHandling(string message) : base(message)
        {

        }
    }
}
