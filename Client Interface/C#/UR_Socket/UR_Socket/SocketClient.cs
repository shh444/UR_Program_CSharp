using System;
using System.Net;
using System.Text;
using System.Net.Sockets;

namespace SocketClient
{
    public class SocketClient
    {
        
        public static Socket client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        public static IPAddress ipAddress;
        public static IPEndPoint remoteEP;
        public static string recivedata;

        public static string Socket_Client_connect(string IpAddr, string Port)
        {
            // Connect to a remote device.  
            try
            {
                ipAddress = IPAddress.Parse(IpAddr);
                remoteEP = new IPEndPoint(ipAddress, Int32.Parse(Port));

                //Connect the socket to the remote endpoint. Catch any errors.  
                client.Connect(remoteEP);
                
                return "Success";
            }
            catch (Exception e)
            {
                return "Fail";
            }
        }
        public string Socket_Client_disconnect()
        {
            try
            {
                client.Shutdown(SocketShutdown.Both);
                client.Dispose();
                client.Close();
                client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                
                return "Success";
            }
            catch (Exception e)
            {
                return "Fail";
            }
        }
        public string Socket_Send(string message)
        {
            try
            {
                // Encode the data string into a byte array.  
                byte[] msg = Encoding.ASCII.GetBytes(message + "\r");

                // Send the data through the socket.  
                int bytesSent = client.Send(msg, msg.Length, SocketFlags.None);

                return "Success";
            }
            catch (Exception e)
            {
                return "Fail";
            }
        }

        public string Socket_receive()
        {
            try
            {
                byte[] Rcvbytes = new byte[2048];
                int bytesRec = client.Receive(Rcvbytes, Rcvbytes.Length, SocketFlags.None);
                recivedata = Encoding.ASCII.GetString(Rcvbytes, 0, bytesRec);
                return recivedata;
            }
            catch (Exception e)
            {
                return "Fail";
            }
        }

        public bool IsSocketConnected()
        {
            try
            {
                return !((client.Poll(1000, SelectMode.SelectRead) && (s.Available == 0)) || !s.Connected);
            }
            catch
            {
                return false;
            }
        }

        public string Socket_client_restart(string IpAddr, string Port)
        {
            try
            {
                Socket_Client_disconnect();
                Socket_Client_connect(IpAddr, Port);

                return "Success";
            }
            catch (Exception e)
            {
                return "Fail";
            }
        }
    }
}
