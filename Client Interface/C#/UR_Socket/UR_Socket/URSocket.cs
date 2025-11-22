using System;
using System.Net;
using System.Text;
using System.Net.Sockets;

namespace URSocket
{
    public class SocketClient
    {
        public static Socket client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        public static IPAddress ipAddress;
        public static IPEndPoint remoteEP;
        public static string recivedata;

        /// <summary>
        /// Socket connection. Return result
        /// </summary>
        /// <param name="IpAddr">Put IP Address</param>
        /// <param name="Port">Put Port</param>
        /// <returns>Connect Success Or Connect Fail</returns>
        public static string Socket_Client_connect(string IpAddr, string Port)
        {
            // Connect to a remote device.  
            try
            {
                ipAddress = IPAddress.Parse(IpAddr);
                remoteEP = new IPEndPoint(ipAddress, Int32.Parse(Port));

                //Connect the socket to the remote endpoint. Catch any errors.  
                client.Connect(remoteEP);
                
                return "Connect Success";
            }
            catch
            {
                return "Connect Fail";
            }
        }

        /// <summary>
        /// Socket Disconnect. Return result
        /// </summary>
        /// <returns>Disconnect Success Or Disconnect Fail</returns>
        public static string Socket_Client_disconnect()
        {
            try
            {
                client.Shutdown(SocketShutdown.Both);
                client.Dispose();
                client.Close();
                client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                
                return "Disconnect Success";
            }
            catch
            {
                return "Disconnect Fail";
            }
        }

        /// <summary>
        /// Socket Send. Return result
        /// </summary>
        /// <param name="message">Put message which you want to send</param>
        /// <returns>Send Success Or Send Fail</returns>
        public static string Socket_Send(string message)
        {
            try
            {
                // Encode the data string into a byte array.  
                byte[] msg = Encoding.ASCII.GetBytes(message + "\r");

                // Send the data through the socket.  
                int bytesSent = client.Send(msg, msg.Length, SocketFlags.None);

                return "Send Success";
            }
            catch
            {
                return "Send Fail";
            }
        }

        /// <summary>
        /// Socket Receive. Return result
        /// </summary>
        /// <returns>Receive Value Or Receive Fail</returns>
        public static string Socket_receive()
        {
            try
            {
                byte[] Rcvbytes = new byte[4096];
                int bytesRec = client.Receive(Rcvbytes, Rcvbytes.Length, SocketFlags.None);
                recivedata = Encoding.ASCII.GetString(Rcvbytes, 0, bytesRec);
                return recivedata;
            }
            catch
            {
                return "Receive Fail";
            }
        }

        /// <summary>
        /// Socket Check connection. Return result
        /// </summary>
        /// <returns>True Or False</returns>
        public static bool IsSocketConnected()
        {
            try
            {
                return !((client.Poll(1000, SelectMode.SelectRead) && (client.Available == 0)) || !client.Connected);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Socket Close and Start again. Return result
        /// </summary>
        /// <param name="IpAddr">Put IP Address</param>
        /// <param name="Port">Put Port</param>
        /// <returns>Restart Success Or Restart Fail</returns>
        public static string Socket_client_restart(string IpAddr, string Port)
        {
            try
            {
                Socket_Client_disconnect();
                Socket_Client_connect(IpAddr, Port);

                return "Restart Success";
            }
            catch
            {
                return "Restart Fail";
            }
        }
    }
}
