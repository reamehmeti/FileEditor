using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSH_3
{
    class EmptyFileException : ApplicationException
    {
        public EmptyFileException()
           : base("The file you have chosen is empty.")
        { }

        public EmptyFileException(string message)
                : base(message)
        { }

        public EmptyFileException(string message, Exception inner)
            : base(message, inner)
        { }
    }
}
