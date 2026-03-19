using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETRaspby
{
    public class UARTEventArgs
    {
        public UARTEventArgs(object sender, string message, LinkedList<ProcessData> list) 
        { 
            Message = message.Trim();
            List = list;

        }
        public string Message { get; private set; }
        public LinkedList<ProcessData> List { get; set; }
    }
}
