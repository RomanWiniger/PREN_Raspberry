using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETRaspby
{
    public class TCPEventArgs
    {
        public TCPEventArgs(object sender, Frame frame, LinkedList<ProcessData> list)
        {
            Frame = frame;
            List = list;
        }

        public Frame Frame { get; private set; }

        public LinkedList<ProcessData> List { get; private set; }
    }
}
