using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace ETRaspby
{
    public class TcpServer
    {
        private TcpListener tcpListener;
        public event EventHandler<TCPEventArgs> TcpReceived;

        public LinkedList<ProcessData> List { get; set; }

        public TcpServer(LinkedList<ProcessData> list)
        {
            int port = 1234;
            List = list;

            IPEndPoint iPEndPoint = new IPEndPoint(IPAddress.Any, port);
            tcpListener = new TcpListener(iPEndPoint);

            tcpListener.Start();
            Console.WriteLine("TCP Server gestartet auf Port " + port);

            Thread t = new Thread(Run);
            t.IsBackground = true;
            t.Start();
        }

        public void Run()
        {
            while (true)
            {
                TcpClient tcpClient = tcpListener.AcceptTcpClient();
                Console.WriteLine("Client connected: " + tcpClient.Client.RemoteEndPoint);

                try
                {
                    NetworkStream networkStream = tcpClient.GetStream();

                    while (true)
                    {
                        byte[] data = ReadExactly(networkStream, 21);
                        Frame frame = DecodeFrame(data);

                        OnTcpReceived(frame);

                        Console.WriteLine(
                            "Frame(nr=" + frame.Nr +
                            ", korrektur_initial=" + frame.KorrekturInitial +
                            ", letztes_teil=" + frame.LetztesTeil +
                            ", x_val_source=" + frame.XValSource +
                            ", y_val_source=" + frame.YValSource +
                            ", x_val_dest=" + frame.XValDest +
                            ", y_val_dest=" + frame.YValDest +
                            ", rot_val_dest=" + frame.RotValDest +
                            ", rot_deg=" + (frame.RotValDest / 10.0).ToString("F1") +
                            ")"
                        );

                        if (frame.LetztesTeil)
                        {
                            Console.WriteLine("Letztes Teil empfangen");
                            break;
                        }
                    }

                    networkStream.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Fehler: " + ex.Message);
                }
                finally
                {
                    tcpClient.Close();
                }
            }
        }
        private void OnTcpReceived(Frame frame)
        {
            TcpReceived?.Invoke(this, new TCPEventArgs(this, frame, this.List));
        }
        private byte[] ReadExactly(NetworkStream stream, int count)
        {
            byte[] buffer = new byte[count];
            int totalRead = 0;

            while (totalRead < count)
            {
                int read = stream.Read(buffer, totalRead, count - totalRead);

                if (read == 0)
                {
                    throw new IOException("Client hat Verbindung geschlossen");
                }

                totalRead += read;
            }

            return buffer;
        }

        private Frame DecodeFrame(byte[] data)
        {
            byte cmd = data[0];

            int nr = cmd & 0b00000111;
            bool korrekturInitial = ((cmd >> 3) & 1) != 0;
            bool letztesTeil = ((cmd >> 4) & 1) != 0;

            int xValSource = ReadInt32BigEndian(data, 1);
            int yValSource = ReadInt32BigEndian(data, 5);
            int xValDest = ReadInt32BigEndian(data, 9);
            int yValDest = ReadInt32BigEndian(data, 13);
            int rotValDest = ReadInt32BigEndian(data, 17);

            return new Frame(
                nr,
                korrekturInitial,
                letztesTeil,
                xValSource,
                yValSource,
                xValDest,
                yValDest,
                rotValDest
            );
        }

        private int ReadInt32BigEndian(byte[] data, int offset)
        {
            return (data[offset] << 24) |
                   (data[offset + 1] << 16) |
                   (data[offset + 2] << 8) |
                   data[offset + 3];
        }

        
    }
}