using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Net;
using System.Net.Sockets;
using URSocket;

namespace UR_Socket
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            //500 - 2 125 - 8 10 - 100
            timer.Interval = 50;
            timer.Tick += new EventHandler(timer_Tick);
            this.button1.MouseDown += new MouseEventHandler(button1_MouseDown);
            this.button1.MouseUp += new MouseEventHandler(button1_MouseUp);
        }

        public static bool Reciving = true;
        public Thread listener;

        #region Button Initalization
        private void button_Connect_Click(object sender, EventArgs e)
        {
            Socket_Client_connect();
        }

        private void button_disconnect_Click(object sender, EventArgs e)
        {
            Socket_Client_disconnect();
        }

        private void button_recieveClear_Click(object sender, EventArgs e)
        {
            richTextBox_Receive.Text = "";
        }

        private void button_Send_Click(object sender, EventArgs e)
        {
            try
            {/*
                if (richTextBox_Send.Text != "")
                {
                    //socket send message
                    URSocket.SocketClient.Socket_Send(richTextBox_Send.Text+"\r\n");
                    richTextBox_state.Text = richTextBox_state.Text + "\rSend = " + richTextBox_Send.Text;
                    richTextBox_Send.Text = "";
                }
                if (richTextBox_Send.Text != "")
                {

                }
                else
                {
                    richTextBox_state.Text = richTextBox_state.Text + "Nothing sent";
                }*/

                //socket send message
                /*
                URSocket.SocketClient.Socket_Send("def move_henry():" + "\n" + "movel(p[0,-0.48,0.1,2.892,-1.007,-0.244])" + "\n" + "movel(p[0.05,-0.48,0.1,2.892,-1.007,-0.244])" + "\n" + "stopl(1)" + "\n" + "end" + "\n" + "move_henry()\n");
                richTextBox_state.Text = "def move_henry():" + "\n" + "movel(p[0,-0.48,0.1,2.892,-1.007,-0.244])" + "\n" + "movel(p[0.05,-0.48,0.1,2.892,-1.007,-0.244])" + "\n" + "stopl(1)" + "\n" + "end" + "\n" + "move_henry()\n";
                richTextBox_Send.Text = "";
                */
                //socket send message
                URSocket.SocketClient.Socket_Send(richTextBox_Send.Text + "\r\n");
                richTextBox_state.Text = richTextBox_state.Text + "\rSend = " + richTextBox_Send.Text;
                richTextBox_Send.Text = "";
            }
            catch (Exception e2)
            {
                richTextBox_state.Text = e2.ToString();
            }
        }
        #endregion

        #region functions
        private void Socket_Client_connect()
        {
            button_Connect.Enabled = false;
            // Connect to a remote device.  
            try
            {
                // Establish the remote endpoint for the socket.   
                string connection = URSocket.SocketClient.Socket_Client_connect(textbox_IPaddress.Text, textbox_Port.Text);
                
                //Connect the socket to the remote endpoint. Catch any errors.  
                richTextBox_state.Text = " Socket connected to " + URSocket.SocketClient.client.RemoteEndPoint.ToString() + "\r";

                // Start the listening thread.
                Reciving = true;
                listener = new Thread(new ThreadStart(receiveMsgFromServer));
                listener.IsBackground = true;
                listener.Start();

                label_connect_state.Text = "Connected";
            }
            catch (Exception e)
            {
                richTextBox_state.Text = e.ToString();
                button_Connect.Enabled = true;
            }
        }
        public void receiveMsgFromServer()
        {
            while (Reciving)
            {
                try
                {
                    //socket receive message
                    string Text = URSocket.SocketClient.Socket_receive();
                    richTextBox_Receive.Invoke(new Action(() => richTextBox_Receive.Text = richTextBox_Receive.Text + Text));
                }
                catch
                {
                    listener.Abort();
                    listener.Join();
                    listener = null;
                    Reciving = false;
                }
            }
        }

        public void Socket_Client_disconnect()
        {
            try
            {
                //socket disconnect
                URSocket.SocketClient.Socket_Client_disconnect();
                button_Connect.Enabled = true;
                label_connect_state.Text = "Disconnected";
                listener.Abort();
                listener.Join();
                listener = null;
                Reciving = false;
            }
            catch (Exception e)
            {
                richTextBox_state.Text = e.ToString();
                label_connect_state.Text = "Disconnected";
            }
        }

        public void socket_client_restart()
        {
            try
            {
                Socket_Client_disconnect();
                Socket_Client_connect();
            }
            catch (Exception e)
            {
                richTextBox_state.Text = e.ToString();
            }
        }
        #endregion

        private void button1_Click(object sender, EventArgs e)
        {

        }

        //마우스 클릭 중인지 알아내는 변수
        bool isClick;
        //처음 타이머를 걸러내기 위한 변수
        bool isFirst = true;
        //마우스 클릭 중인지 알아내는 변수
        bool isClickD;
        //처음 타이머를 걸러내기 위한 변수
        bool isFirstD = true;
        //마우스 클릭 중인지 알아내는 변수
        bool isClickR;
        //처음 타이머를 걸러내기 위한 변수
        bool isFirstR = true;
        //마우스 클릭 중인지 알아내는 변수
        bool isClickL;
        //처음 타이머를 걸러내기 위한 변수
        bool isFirstL = true;

        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        int ABC = 0;

        void timer_Tick(object sender, EventArgs e)
        {
            if (!isFirst | !isFirstD| !isFirstL| !isFirstR)
            {
                if (isClick | isClickD | isClickR | isClickL)
                {
                    try
                    {
                        //socket send message
                        //richTextBox_state.Text = "speedl([0,0,0.05,0,0,0],0.3,0.7)\r";
                        //richTextBox_Send.Text = "popup(\"Hi\")"+"\r";
                        if (isClick)
                        {
                            richTextBox_Send.Text = "speedl([0,0,0.05,0,0,0],0.3,0.20)" + "\r";
                        }
                        else if (isClickD)
                        {
                            richTextBox_Send.Text = "speedl([0,0,-0.05,0,0,0],0.3,0.20)" + "\r";
                        }
                        else if (isClickR)
                        {
                            richTextBox_Send.Text = "speedl([0,0.05,0,0,0,0],0.3,0.20)" + "\r";
                        }
                        else if (isClickL)
                        {
                            richTextBox_Send.Text = "speedl([0,-0.05,0,0,0,0],0.3,0.20)" + "\r";
                        }
                        URSocket.SocketClient.Socket_Send(richTextBox_Send.Text);
                        richTextBox_state.Text = richTextBox_state.Text + "\rSend = " + richTextBox_Send.Text;
                        richTextBox_Send.Text = "";
                    }
                    catch (Exception e2)
                    {
                        richTextBox_state.Text = e2.ToString();
                    }
                }
                isFirst = true;
                isFirstD = true;
                isFirstR = true;
                isFirstL = true;
                return;
            }
            isFirst = !isFirst;
            isFirstD = !isFirstD;
            isFirstR = !isFirstL;
            isFirstL = !isFirstL;
        }

        private void button1_MouseDown(object sender, MouseEventArgs e)
        {
            isClick = true;
            isFirst = true;
            timer.Start();
        }

        private void button1_MouseUp(object sender, MouseEventArgs e)
        {
            isClick = false;
        }

        private void button2_MouseUp(object sender, MouseEventArgs e)
        {
            isClickR = false;
        }

        private void button2_MouseDown(object sender, MouseEventArgs e)
        {
            isClickR = true;
            isFirstR = true;
            timer.Start();
        }

        private void button4_MouseUp(object sender, MouseEventArgs e)
        {
            isClickD = false;
        }

        private void button4_MouseDown(object sender, MouseEventArgs e)
        {
            isClickD = true;
            isFirstD = true;
            timer.Start();
        }

        private void button3_MouseUp(object sender, MouseEventArgs e)
        {
            isClickL = false;
        }

        private void button3_MouseDown(object sender, MouseEventArgs e)
        {
            isClickL = true;
            isFirstL = true;
            timer.Start();
        }
    }
}