using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Codeteam.Domain.Exceptions
{
    public class SecurityException : Exception
    {
        public SecurityException()
        {
        }

        public SecurityException(string message) : base(message)
        {
        }

        public override bool Equals(object obj)
        {
            return obj is SecurityException exception &&
                   EqualityComparer<IDictionary>.Default.Equals(Data, exception.Data) &&
                   HelpLink == exception.HelpLink &&
                   HResult == exception.HResult &&
                   EqualityComparer<Exception>.Default.Equals(InnerException, exception.InnerException) &&
                   Message == exception.Message &&
                   Source == exception.Source &&
                   StackTrace == exception.StackTrace &&
                   EqualityComparer<MethodBase>.Default.Equals(TargetSite, exception.TargetSite);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Data, HelpLink, HResult, InnerException, Message, Source, StackTrace, TargetSite);
        }
    }
}
