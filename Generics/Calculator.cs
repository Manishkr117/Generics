using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics
{
    public class Calculator
    {
        public bool AreEqual<T>(T a, T b)
        {
            return a.Equals(b);
        }
    }
}
