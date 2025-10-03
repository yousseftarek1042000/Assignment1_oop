using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1_OOP
{
    [Flags]
    public enum Permission
    {
        None = 0,
        Read = 1,
        Write = 2,
        Delete = 3,
        Execute = 4
    }
}
