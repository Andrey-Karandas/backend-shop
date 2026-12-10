using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions
{
    public class DuplicateFieldException : Exception
    {
        public string Field { get; }

        public DuplicateFieldException(string field, string message) : base(message)
        {
            Field = field;
        }
    }
}
