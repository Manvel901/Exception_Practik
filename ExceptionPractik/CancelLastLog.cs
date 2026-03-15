using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionPractik
{
    internal class CancelLastLog
    {
        public CancelLog CancelLog { get; private set; }
        public int CancelArgument { get; private set; }

        public CancelLastLog(CancelLog cancelLog, int cancelArgument)
        {
            CancelLog = cancelLog;
            CancelArgument = cancelArgument;
        }

        public static implicit operator CancelLog(CancelLastLog v)
        {
            throw new NotImplementedException();
        }
    }
}
