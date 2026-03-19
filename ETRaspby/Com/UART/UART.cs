using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace ETRaspby
{
    public class UART
    {
        public event EventHandler<UARTEventArgs> UARTReceived;
        SerialPort port;
        public LinkedList<ProcessData> List { get; set; }

        public UART(LinkedList<ProcessData> list) 
        {
            port = new SerialPort("/dev/ttyAMA4", 57600, Parity.None, 8, StopBits.One);
            port.NewLine = "\n";
            port.ReadTimeout = 200;//when nothing happens make a Timeout
            port.Open();

            List = list;

            Thread Listener = new Thread(Read);
            Listener.IsBackground = true;
            Listener.Start();
        }

        private void OnUARTReceived(string message)
        {
            UARTReceived?.Invoke(this, new UARTEventArgs(this,message, this.List));
        }


        
        public void Write(string command)
        {
            port.WriteLine(command);
        }
        
        public void Read()
        {
            while (port.IsOpen)
            {
                try

                {
                    string message = port.ReadLine();
                    Console.WriteLine(message);
                    OnUARTReceived(message);//shoots event for a new Message
                }

                catch (TimeoutException)
                {
                    // nothing received
                }
            }
        }

        public void EndCommunication()
        {
            port.Close();
        }

    }
}
