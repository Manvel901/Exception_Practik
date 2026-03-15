using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionPractik
{
    internal interface ICalc
    {
        public event EventHandler<EventArgs> GotResults;
        public void Sum(int value);
        public void Substruct(int value);
        public void Multiply(int value);
        public void Divide(int value); 
        public void CancelLast();
    }
}
