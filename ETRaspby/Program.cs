#define DEBUG_MODE
//#define LIVE_MODE


using System.IO.Ports;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System;
using System.Threading;
using ETRaspby.Structs;
using System.Collections.Generic;
using System.ComponentModel.Design;



namespace ETRaspby
{
    public class Program
    {
        static UART uart;
        static void Main(string[] args)
        {
            //    Data Processing List (LinkedList)
            //
            //    ┌───────────────┐     ┌───────────────┐     ┌───────────────┐
            //    │  ProcessData  │ --> │  ProcessData  │ --> │  ProcessData  │
            //    │   (First)     │     │               │     │    (Last)     │
            //    └───────────────┘     └───────────────┘     └───────────────┘
            //            ↑                                           │
            //            │                                           │
            //        new element                             is being processed
            //         From TCP                                  and removed
            //                                              Communication via UART

            LinkedList<ProcessData> list = new LinkedList<ProcessData>();


            ///////////////////////////////////////////////////////////////////////////////////////////
            ///  START COMMUNICATION (UART/TCP)
            ///////////////////////////////////////////////////////////////////////////////////////////

            UART uart = new UART(list); //connect and start the Listener for the UART communication
            uart.UARTReceived += UartReceived;


            TcpServer tcpServer = new TcpServer(list);//start the listener for the Tcp communication
            tcpServer.TcpReceived += TcpReceived;

            // TODO: Warum einen 2ten TCP-Server????
            new TcpServer(list);//start the listener of the Tcp communication for the data off the solving Process

            ///////////////////////////////////////////////////////////////////////////////////////////
            ///  PROCESS DATA
            ///////////////////////////////////////////////////////////////////////////////////////////
            while (true) {
                while (list == null) {; }   // Wait for an Element is added

                while (true)

                    if (list.Last.Value.DataNew)               // When Set: Start Processing
                    {
                        list.Last.Value.ProcessSequence(uart);
                        list.RemoveLast();
                    }
                    else { Console.WriteLine("Error Dataset"); }

            }
            // neverEnding
        }

        private static void TcpReceived(object sender, TCPEventArgs e)
        {
            float xValCurr = 0;
            float yValCurr = 0;
            float zValTable = -40.0f;
            float zValLift = 10.0f;
            
    

            ///////////////////////////////////////////////////////////////////////////////////////////
            ///  ADD TO LIST
            ///////////////////////////////////////////////////////////////////////////////////////////
            e.List.AddFirst(new ProcessData());


            ///////////////////////////////////////////////////////////////////////////////////////////
            ///  CACLULATE WAY
            ///////////////////////////////////////////////////////////////////////////////////////////

            // Calculate intermediate Points both in Angle and XYZ
            e.List.First.Value.WayPoints = new WayPoints(   xValCurr, e.Frame.XValSource, e.Frame.XValDest,
                                                            yValCurr, e.Frame.YValSource, e.Frame.YValDest,
                                                            zValLift, zValTable);

            // Calculate Angle difference and AngleDifference in Steps
            e.List.First.Value.WayParts = new WayParts(e.List.First.Value.WayPoints);

            // Add Rotation 
            e.List.First.Value.RotationAng = e.Frame.RotValDest/10;                       //TODO: Correct?
            e.List.First.Value.RotationSteps = e.List.First.Value.RotationAng *1000;      //TODO: Correct?

            e.List.First.Value.DataNew = true;      // Start Initiator for Processing Data
        }


        private static void UartReceived(object? sender, UARTEventArgs e)
        {
            // Message: id index done error
            // Example: "182 4 1 0"

            string[] parts = e.Message.Split(' ');

            int id = int.Parse(parts[0]);       // Currently unused
            int index = int.Parse(parts[1]);

            bool done = parts[2] == "1";
            bool error = parts[3] == "1";

            if (e.List.Last.Value.ReadoutActive)
            {
                e.List.Last.Value.WayParts.Done[id] = done;
                e.List.Last.Value.WayParts.Error[id] = error;
            }
            else { Console.WriteLine("Error: Answer from Tiny dosn't adress current Dataset!!"); }

            Console.WriteLine($"From The Event: {e.Message}");
        }

    }
}
