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
using System.Data.SqlClient;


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
            checkedListBox1.SetItemChecked(0, true);
            
        }

        public static Socket client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        public static IPEndPoint newPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 6000);
        public static Socket dashboard = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        
        public static int msgRec = 0;
        public static String msgConverted = "";
        public static bool Reciving = true;
        public static byte[] bytes = new byte[2048];
        public Thread listener;
        public Thread showing;
        public Thread D_gridset;

        public string SelectedData = "";

        public int LengthofOverallPackage;
        public int[] Packageloc = new int[100];
        public int[] Packagetyp = new int[100];
        public char robotMessageType;
        public int LNum;
        public int CNum;
        public bool Chk_Flag = false;
        public bool Chk_Flag2 = false;

        private SqlDataAdapter da;
        private DataTable dt;

        public enum RobotModeData { Packagelength, Packagetype, Timestamp, PhysicalRobotConnected, RealRobotEnabled, RobotPowerOn, EmergencyStopped, ProtectiveStopped, ProgramRunning, ProgramPaused, RobotMode, ControlMode, TargetSpeedFraction, SpeedScaling, TargetSpeedFractionLimit, reserved };
        public enum JointData { Packagelength, Packagetype, J1_q_actual, J1_q_target, J1_qd_actual, J1_I_actual, J1_V_actual, J1_T_motor, J1_T_micro, J1_jointMode, J2_q_actual, J2_q_target, J2_qd_actual, J2_I_actual, J2_V_actual, J2_T_motor, J2_T_micro, J2_jointMode, J3_q_actual, J3_q_target, J3_qd_actual, J3_I_actual, J3_V_actual, J3_T_motor, J3_T_micro, J3_jointMode, J4_q_actual, J4_q_target, J4_qd_actual, J4_I_actual, J4_V_actual, J4_T_motor, J4_T_micro, J4_jointMode, J5_q_actual, J5_q_target, J5_qd_actual, J5_I_actual, J5_V_actual, J5_T_motor, J5_T_micro, J5_jointMode, J6_q_actual, J6_q_target, J6_qd_actual, J6_I_actual, J6_V_actual, J6_T_motor, J6_T_micro, J6_jointMode };
        public enum RobotPackageType { RobotModeData, JointData, ToolData, MasterboardData, Cartesianinfo, KinematicsInfo, ConfigurationData, ForceModeData, AdditionalInfo, CalibrationData, SafetyData, ToolCommunicationInfo, ToolModeInfo, SingularityInfo, VesionMessage=20 };
        public enum ToolData { Packagelength, packageType, analogInputRange0, analogInputRange1, analogInput0, analogInput1, toolVoltage48V, toolOutputVoltage, toolCurrent, toolTemperature, toolMode };
        public enum MasterboardData { Packagelength, packageType, digitalInputBits, digitalOutputBits, analogInputRange0, analogInputRange1, analogInput0, analogInput1, analogOutputDomain0, analogOutputDomain1, analogOutput0, analogOutput1, masterBoardTemperature, robotVoltage48V, robotCurrent, masterIOCurrent, safetyMode, InReducedMode, euromap67InterfaceInstalled, InternalUsed, operationalModeSelectorInput, threePositionEnablingDeviceInput, InternalUsed2 };
        public enum Cartesianinfo { Packagelength, packageType, X, Y, Z, Rx, Ry, Rz, TCPOffsetX, TCPOffsetY, TCPOffsetZ, TCPOffsetRx, TCPOffsetRy, TCPOffsetRz };
        public enum ForceModeData { Packagelength, packageType, Fx, Fy, Fz, Frx, Fry, Frz, robotDexterity };
        public enum AdditionalInfo { Packagelength, packageType, tpButtonState, freedriveButtonEnabled, IOEnabledFreedrive, reserved };
        public enum CalibrationData { Packagelength, packageType, Fx, Fy, Fz, Frx, Fry, Frz };
        public enum ToolCommunicationInfo { Packagelength, packageType, toolCommunicationIsEnabled, baudRate, parity, stopBits, RxIdleChars, TxIdleChars };
        public enum ToolModeInfo { Packagelength, packageType, outputmode, digtaloutputmodeoutput0, digtaloutputmodeoutput1 };
        public enum SingularityInfo { Packagelength, packageType, singularitySeverity, singularityType };




        public string[] TEST = new string[100];
        public string[] TEST2 = new string[100];
        public bool[] GetFlag = new bool[100];

        //int ABC = RobotStatePackageTypes.RobotModeData[(int)RobotModeData.Packagelength];
        static class RobotStatePackageTypes
        {
            public static string[] RobotModeData = { "Integer", "Uchar", "Uint64", "Boolean", "Boolean", "Boolean", "Boolean", "Boolean", "Boolean", "Boolean", "Uchar", "Uchar", "Double", "Double", "Double", "Uchar" };
            public static string[] JointData = { "Integer", "Uchar", "Double", "Double", "Double", "Float", "Float", "Float", "Float", "Float", "Uint8", "Double", "Double", "Double", "Float", "Float", "Float", "Float", "Float", "Uint8", "Double", "Double", "Double", "Float", "Float", "Float", "Float", "Float", "Uint8", "Double", "Double", "Double", "Float", "Float", "Float", "Float", "Float", "Uint8", "Double", "Double", "Double", "Float", "Float", "Float", "Float", "Float", "Uint8", "Double", "Double", "Double", "Float", "Float", "Float", "Float", "Float", "Uint8" };
            public static string[] ToolData = { "Integer", "Uchar", "Uchar", "Uchar", "Double", "Double", "Float", "Uchar", "Float", "Float", "Uint8" };
            //해야함
            public static string[] MasterboardData = { "Integer", "Uchar", "Integer", "Integer", "Uchar", "Uchar", "Double", "Double", "Char", "Char", "Double", "Double", "Float", "Float", "Float", "Float", "Uchar", "Uint8", "Char", "Uint32", "Uint8", "Uint8", "Uchar" };         
            public static string[] Cartesianinfo = { "Integer", "Uchar", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double" };
            //여기 까지 검토            
            //해야함
            public static string[] Kinematicsinfo = { "Integer", "Uint32", "Uint32", "Uint32", "Uint32", "Uint32", "Uint32", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Uint32" };
            //해야함
            public static string[] ConfigurationData = { "Integer", "Uchar", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Double", "Integer", "Integer", "Integer", "Integer" };
            public static string[] ForceModeData = { "Integer", "Uchar", "Double", "Double", "Double", "Double", "Double", "Double", "Double" };
            public static string[] AdditionalInfo = { "Integer", "Uchar", "Uchar", "Boolean", "Boolean", "Uchar" };
            public static string[] CalibrationData = { "Integer", "Uchar", "Double", "Double", "Double", "Double", "Double", "Double" };
            public static string[] SafetyData = { "Integer", "Uchar" };
            public static string[] ToolCommunicationInfo = { "Integer", "Uchar", "Boolean", "Uint32", "Uint32", "Uint32", "Float", "Float" };
            public static string[] ToolModeInfo = { "Integer", "Uchar", "Uint8", "Uint8", "Uint8"};
            public static string[] SingularityInfo = { "Integer", "Uchar", "Uint8", "Uint8" };
            // not developed yet CharArray - valuelength
            public static string[] VesionMessage = { "Integer", "Uchar", "Uint64", "Char", "Char", "Char", "CharArray", "Uchar", "Uchar", "Integer", "Integer", "CharArray" };
        }




        public class DataType
        {
            public int Integer = 4;
            public int Uchar = 1;
            public int Uint64 = 8;
            public int Boolean = 1;
            public int Double = 8;
            public int Float = 4;
            public int Uint32 = 4;
            public int Uint8 = 1;
            public int Char = 1;
        }

        public static Int16 ToInt16(byte[] data, int offset)
        {
            if (BitConverter.IsLittleEndian)
            {
                return BitConverter.ToInt16(BitConverter.IsLittleEndian ? data.Skip(offset).Take(2).Reverse().ToArray() : data, 0);
            }
            return BitConverter.ToInt16(data, offset);
        }

        public static Int32 ToInt32(byte[] data, int offset)
        {
            if (BitConverter.IsLittleEndian)
            {
                return BitConverter.ToInt32(BitConverter.IsLittleEndian ? data.Skip(offset).Take(4).Reverse().ToArray() : data, 0);
            }
            return BitConverter.ToInt32(data, offset);
        }

        public static Int64 ToInt64(byte[] data, int offset)
        {
            if (BitConverter.IsLittleEndian)
            {
                return BitConverter.ToInt64(BitConverter.IsLittleEndian ? data.Skip(offset).Take(8).Reverse().ToArray() : data, 0);
            }
            return BitConverter.ToInt64(data, offset);
        }

        public static UInt64 ToUInt64(byte[] data, int offset)
        {
            if (BitConverter.IsLittleEndian)
            {
                return BitConverter.ToUInt64(BitConverter.IsLittleEndian ? data.Skip(offset).Take(8).Reverse().ToArray() : data, 0);
            }
            return BitConverter.ToUInt64(data, offset);
        }

        public int II = 0;

        static DateTime GetDTCTime(ulong nanoseconds, ulong ticksPerNanosecond)
        {
            DateTime pointOfReference = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            long ticks = (long)(nanoseconds / ticksPerNanosecond);
            return pointOfReference.AddTicks(ticks);
        }

        static DateTime GetDTCTime(ulong nanoseconds)
        {
            return GetDTCTime(nanoseconds, 100);
        }
        private void GetPackageLoc()
        {
            int j = 0;
            int LengthofSubPackage = ToInt32(bytes, 5);
            Packageloc[j] = 5;
            Packagetyp[j] = bytes[Packageloc[j]+4];
            GetFlag[0] = true;

            j = j + 1;
            for (; Packageloc[j - 1] + LengthofSubPackage < LengthofOverallPackage; j++)
            {
                Packageloc[j] = Packageloc[j - 1] + LengthofSubPackage;
                Packagetyp[j] = bytes[Packageloc[j] + 4];
                LengthofSubPackage = ToInt32(bytes, Packageloc[j]);

                GetFlag[Packagetyp[j]] = true;

            }
        }
        public void showmsgbox()
        {
            while(true)
            {
                richTextBox_Receive.Invoke(new Action(() => richTextBox_Receive.Text = ""));

                if (GetFlag[(int)my_type] == true)
                {
                    for (int q = 0; q < my_enum.Length; q++)
                    {
                        if (q > my_enum.Length)
                        {
                            q = my_enum.Length;
                        }
                        else
                        {
                            object Temp_Data = my_enum.GetValue(q);
                            richTextBox_Receive.Invoke(new Action(() => richTextBox_Receive.Text = richTextBox_Receive.Text + Temp_Data + " = " + TEST[q] + "\r"));
                        }
                    }
                }
                else
                {
                    richTextBox_Receive.Invoke(new Action(() => richTextBox_Receive.Text = "No Data"));
                }

                Task.Delay(1000).Wait();

            }
        }
        
        public Array my_enum = Enum.GetValues(typeof(Cartesianinfo));
        public Array my_enum_class = RobotStatePackageTypes.Cartesianinfo;
        public RobotPackageType my_type= RobotPackageType.Cartesianinfo;
        private string[] parsingData(Array myenumclass, RobotPackageType mytype)
        {
            string[] Pdata = new string[100];
            LengthofOverallPackage = ToInt32(bytes, 0);
            int LengthofSubPackage = ToInt32(bytes, 5);
            if (LengthofOverallPackage < 500 || LengthofSubPackage==0)
            {
                return Pdata;
            }
            GetPackageLoc();

            int currentnum = Packageloc[0];
            for (int x = 0; x < 50; x++)
            {

                if ((char)mytype == Packagetyp[x])
                {
                    currentnum = Packageloc[x];
                    break;
                }
            }
            LengthofSubPackage = ToInt32(bytes, currentnum);
            int PackageType = bytes[currentnum + 4];
            int j = 0;

            for (int i = 0; i < LengthofSubPackage; i++)
            {
                if (myenumclass.Length <= j)
                {
                    break;
                }
                if (myenumclass.GetValue(j).ToString() == "Boolean")
                {
                    Pdata[j] = BitConverter.ToBoolean(bytes, i + currentnum).ToString();
                    j++;
                }
                else if (myenumclass.GetValue(j).ToString() == "Uchar" || myenumclass.GetValue(j).ToString() == "Char" || myenumclass.GetValue(j).ToString() == "Uint8")
                {
                    Pdata[j] = bytes[i + currentnum].ToString();
                    j++;
                }
                else if (myenumclass.GetValue(j).ToString() == "Integer" || myenumclass.GetValue(j).ToString() == "Float" || myenumclass.GetValue(j).ToString() == "Uint32")
                {
                    Pdata[j] = BitConverter.ToInt32(BitConverter.IsLittleEndian ? bytes.Skip(i + currentnum).Take(4).Reverse().ToArray() : bytes, 0).ToString();
                    j++;
                    i = i + 3;
                }
                else if (myenumclass.GetValue(j).ToString() == "Uint64")
                {
                    TimeSpan Controllerbegintime = new TimeSpan();
                    Controllerbegintime = TimeSpan.FromTicks((long)ToUInt64(bytes, i + currentnum) * 10);
                    Pdata[j] = string.Format("{0}h{1}m{2}s{3}ms", Controllerbegintime.Hours, Controllerbegintime.Minutes, Controllerbegintime.Seconds, Controllerbegintime.Milliseconds); ;
                    j++;
                    i = i + 7;
                }
                else if (myenumclass.GetValue(j).ToString() == "Double")
                {
                    Pdata[j] = BitConverter.ToDouble(BitConverter.IsLittleEndian ? bytes.Skip(i + currentnum).Take(8).Reverse().ToArray() : bytes, 0).ToString();
                    j++;
                    i = i + 7;
                }
            }
            return Pdata;
        }

        public void receiveMsgFromServer()
        {
            byte[] Rcvbytes = new byte[2048];
            client.NoDelay = true;
            //ManualResetEvent signal = new ManualResetEvent(false);
            showing = new Thread(new ThreadStart(showmsgbox));
            showing.IsBackground = true;
            showing.Start();

            while (true)
            {
               // try
               // {
                    int bytesRec = client.Receive(Rcvbytes, 0, 2047, SocketFlags.None);
                    string Text = Encoding.ASCII.GetString(Rcvbytes, 0, bytesRec);

                    for (; II < 2044; II++)
                    {
                        if(CNum>0 && LNum< 3000)
                        {
                            Array.Copy(Rcvbytes, 0, bytes, CNum+1, LNum);
                            CNum = 0;
                            LNum = 0;
                            break;
                        }
                        if (Rcvbytes[II] == 16 && Rcvbytes[II + 5] == 0)
                        {
                            if(ToInt32(Rcvbytes, II - 4)+ II - 4 >= 2048 && II >= 4)
                            {
                                CNum = 2047 - (II - 4);
                                LNum = ToInt32(Rcvbytes, II - 4) - CNum;
                                Array.Copy(Rcvbytes, II - 4, bytes, 0, CNum);
                                II = 9999;
                                break;
                            }   
                            else
                            {
                                Array.Copy(Rcvbytes, II - 4, bytes,  0, ToInt32(Rcvbytes, II - 4));
                                break;
                            }
                        }
                    }
                int LengthofSubPackage = ToInt32(bytes, 5);
                LengthofOverallPackage = ToInt32(bytes, 0);
                if (II!=2044 && II != 9999 && LengthofOverallPackage > 500 && LengthofSubPackage != 0)
                {
                        GetPackageLoc();

                        int currentnum = Packageloc[0];
                        for (int x = 0; x<50 ; x++)
                        {
                            
                            if ((char)my_type == Packagetyp[x])
                            {
                                currentnum = Packageloc[x];
                                break;
                            }
                        }
                        LengthofSubPackage = ToInt32(bytes, currentnum);
                        int PackageType = bytes[currentnum+4];
                        int j = 0;
                        
                        
                        for (int i = 0; i < LengthofSubPackage; i++)
                        {
                            if(my_enum_class.Length <= j)
                            {
                                break;
                            }
                            if (my_enum_class.GetValue(j).ToString() == "Boolean")
                            {
                                TEST[j] = BitConverter.ToBoolean(bytes, i + currentnum).ToString();
                                j++;
                            }
                            else if (my_enum_class.GetValue(j).ToString() == "Uchar" || my_enum_class.GetValue(j).ToString() == "Char" || my_enum_class.GetValue(j).ToString() == "Uint8")
                            {
                                TEST[j] = bytes[i + currentnum].ToString();
                                j++;
                            }
                            else if (my_enum_class.GetValue(j).ToString() == "Integer" || my_enum_class.GetValue(j).ToString() == "Float" || my_enum_class.GetValue(j).ToString() == "Uint32")
                            {
                                TEST[j] = BitConverter.ToInt32(BitConverter.IsLittleEndian ? bytes.Skip(i + currentnum).Take(4).Reverse().ToArray() : bytes, 0).ToString();
                                j++;
                                i = i + 3;
                            }
                            else if (my_enum_class.GetValue(j).ToString() == "Uint64")
                            {
                                TimeSpan Controllerbegintime = new TimeSpan();
                                Controllerbegintime = TimeSpan.FromTicks((long)ToUInt64(bytes, i + currentnum) * 10);
                                TEST[j] = string.Format("{0}h{1}m{2}s{3}ms", Controllerbegintime.Hours, Controllerbegintime.Minutes, Controllerbegintime.Seconds, Controllerbegintime.Milliseconds); ;
                                j++;
                                i = i + 7;
                            }
                            else if (my_enum_class.GetValue(j).ToString() == "Double")
                            {
                                TEST[j] = BitConverter.ToDouble(BitConverter.IsLittleEndian ? bytes.Skip(i + currentnum).Take(8).Reverse().ToArray() : bytes, 0).ToString();
                                j++;
                                i = i + 7;
                            }
                        }

                        Chk_Flag = false;
                    }
                    if(II == 9999)
                    {
                        Thread.Sleep(40);
                        Array.Clear(Rcvbytes, 0, Rcvbytes.Length);
                        Thread.Sleep(40);
                        II = 0;
                    }
                    else
                    {
                        Array.Clear(Rcvbytes, 0, Rcvbytes.Length);
                        Thread.Sleep(40);
                        Array.Clear(Packageloc, 0, Packageloc.Length);
                        Array.Clear(Packagetyp, 0, Packagetyp.Length);
                        II = 0;
                        Chk_Flag = true;
                }



        /*}
        catch (Exception e)
        {
            richTextBox_Receive.Invoke(new Action(() => richTextBox_Receive.Text = e.ToString()));
            showing.Abort();
            showing.Join();
            showing = null;
            listener.Abort();
            listener.Join();
            listener = null;
            Reciving = false;
        }*/
    }
        }

        public void Socket_Client_disconnect()
        {
            try
            {
                client.Shutdown(SocketShutdown.Both);
                client.Dispose();
                client.Close();
                client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                button_Connect.Enabled = true;
                label_connect_state.Text = "Disconnected";
            }
            catch (Exception e2)
            {
                richTextBox_state.Text = e2.ToString();
                label_connect_state.Text = "Disconnected";
            }
        }

        public void socket_client_restart()
        {
            try
            {
                client.Shutdown(SocketShutdown.Both);
                client.Dispose();
                client.Close();
                client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                button_Connect.Enabled = true;
                label_connect_state.Text = "Disconnected";
                Socket_Client_connect();
            }
            catch (Exception e2)
            {
                richTextBox_state.Text = e2.ToString();
                label_connect_state.Text = "Disconnected";
            }
        }

        private void Socket_Client_connect()
        {
            // Data buffer for incoming data.  
            button_Connect.Enabled = false;
            // Connect to a remote device.  
            try
            {
                // Establish the remote endpoint for the socket.  
                // This example uses port 11000 on the local computer.  
                IPAddress ipAddress = IPAddress.Parse(textbox_IPaddress.Text);
                IPEndPoint remoteEP = new IPEndPoint(ipAddress, Int32.Parse(textbox_Port.Text));
                client.NoDelay = true;

                //Connect the socket to the remote endpoint. Catch any errors.  
                try
                {
                    client.ReceiveTimeout = -1;
                    client.Connect(remoteEP);
                    richTextBox_state.Text = "Socket connected to " + client.RemoteEndPoint.ToString();
                    // Start the listening thread.
                    listener = new Thread(new ThreadStart(receiveMsgFromServer));
                    listener.IsBackground = true;
                    listener.Start();

                    //receiveMsgFromServer();
                    label_connect_state.Text = "Connected";
                }
                catch (ArgumentNullException ane)
                {
                    richTextBox_state.Text = "ArgumentNullException : " + ane.ToString();
                    button_Connect.Enabled = true;
                    label_connect_state.Text = "Disconnected";
                }
                catch (SocketException se)
                {
                    richTextBox_state.Text = "SocketException : " + se.ToString();
                    button_Connect.Enabled = true;
                    label_connect_state.Text = "Disconnected";
                }
                catch (Exception e2)
                {
                    richTextBox_state.Text = "Unexpected exception : " + e2.ToString();
                    button_Connect.Enabled = true;
                    label_connect_state.Text = "Disconnected";
                }
            }
            catch (Exception e2)
            {
                richTextBox_state.Text = e2.ToString();
                button_Connect.Enabled = true;
            }
        }
        private void button_recieveClear_Click(object sender, EventArgs e)
        {
            richTextBox_Receive.Text = "";
        }

        public void button_Connect_Click(object sender, EventArgs e)
        {
            Socket_Client_connect();
        }

        public bool IsSocketConnected(Socket s)
        {
            try
            {
                return !((s.Poll(1000, SelectMode.SelectRead) && (s.Available == 0)) || !s.Connected);
            }
            catch
            {
                return false;
            }
        }

        private void button_disconnect_Click_1(object sender, EventArgs e)
        {
            try
            {
                if(showing != null)
                {
                    showing.Abort();
                    showing.Join();
                    showing = null;
                }
                if (listener != null)
                {
                    listener.Abort();
                    listener.Join();
                    listener = null;
                }
                client.Shutdown(SocketShutdown.Both);
                client.Dispose();
                client.Close();
                client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                button_Connect.Enabled = true;
                label_connect_state.Text = "Disconnected";
            }
            catch (Exception e2)
            {
                richTextBox_state.Text = e2.ToString();
                label_connect_state.Text = "Disconnected";
            }
        }

        private void button_recieveClear_Click_1(object sender, EventArgs e)
        {
            richTextBox_Receive.Text = "";
        }

        private void checkedListBox1_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.NewValue == CheckState.Checked)
                for (int ix = 0; ix < checkedListBox1.Items.Count; ++ix)
                    if (e.Index != ix) checkedListBox1.SetItemChecked(ix, false);
            while(Chk_Flag || Chk_Flag2)
            {
                Task.Delay(1000).Wait();
            }

            switch (e.Index)
            {
                case 0:
                    my_enum = Enum.GetValues(typeof(RobotModeData));
                    my_enum_class = RobotStatePackageTypes.RobotModeData;
                    my_type = RobotPackageType.RobotModeData;
                    break;
                case 1:
                    my_enum = Enum.GetValues(typeof(JointData));
                    my_enum_class = RobotStatePackageTypes.JointData;
                    my_type = RobotPackageType.JointData;
                    break;
                case 2:
                    my_enum = Enum.GetValues(typeof(ToolData));
                    my_enum_class = RobotStatePackageTypes.ToolData;
                    my_type = RobotPackageType.ToolData;
                    break;
                case 3:
                    my_enum = Enum.GetValues(typeof(MasterboardData));
                    my_enum_class = RobotStatePackageTypes.MasterboardData;
                    my_type = RobotPackageType.MasterboardData;
                    break;
                case 4:
                    my_enum = Enum.GetValues(typeof(Cartesianinfo));
                    my_enum_class = RobotStatePackageTypes.Cartesianinfo;
                    my_type = RobotPackageType.Cartesianinfo;
                    break;
                case 5:
                    my_enum = Enum.GetValues(typeof(ForceModeData));
                    my_enum_class = RobotStatePackageTypes.ForceModeData;
                    my_type = RobotPackageType.ForceModeData;
                    break;
                case 6:
                    my_enum = Enum.GetValues(typeof(AdditionalInfo));
                    my_enum_class = RobotStatePackageTypes.AdditionalInfo;
                    my_type = RobotPackageType.AdditionalInfo;
                    break;
                case 7:
                    my_enum = Enum.GetValues(typeof(CalibrationData));
                    my_enum_class = RobotStatePackageTypes.CalibrationData;
                    my_type = RobotPackageType.CalibrationData;
                    break;
                case 8:
                    my_enum = Enum.GetValues(typeof(ToolCommunicationInfo));
                    my_enum_class = RobotStatePackageTypes.ToolCommunicationInfo;
                    my_type = RobotPackageType.ToolCommunicationInfo;
                    break;
                case 9:
                    my_enum = Enum.GetValues(typeof(ToolModeInfo));
                    my_enum_class = RobotStatePackageTypes.ToolModeInfo;
                    my_type = RobotPackageType.ToolModeInfo;
                    break;
                case 10:
                    my_enum = Enum.GetValues(typeof(SingularityInfo));
                    my_enum_class = RobotStatePackageTypes.SingularityInfo;
                    my_type = RobotPackageType.SingularityInfo;
                    break;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //int currentnum = 303;
            //dataGridView1.Rows.Add(BitConverter.ToDouble(BitConverter.IsLittleEndian ? bytes.Skip(5 + currentnum).Take(8).Reverse().ToArray() : bytes, 0), BitConverter.ToDouble(BitConverter.IsLittleEndian ? bytes.Skip(12 + currentnum).Take(8).Reverse().ToArray() : bytes, 0), BitConverter.ToDouble(BitConverter.IsLittleEndian ? bytes.Skip(19 + currentnum).Take(8).Reverse().ToArray() : bytes, 0), BitConverter.ToDouble(BitConverter.IsLittleEndian ? bytes.Skip(26 + currentnum).Take(8).Reverse().ToArray() : bytes, 0), BitConverter.ToDouble(BitConverter.IsLittleEndian ? bytes.Skip(33 + currentnum).Take(8).Reverse().ToArray() : bytes, 0), BitConverter.ToDouble(BitConverter.IsLittleEndian ? bytes.Skip(40 + currentnum).Take(8).Reverse().ToArray() : bytes, 0));
            dataGridView1.Rows.Add(dataGridView1.RowCount,TEST[2], TEST[3], TEST[4], TEST[5], TEST[6], TEST[7]);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //string[] ABC;
            //ABC = parsingData(RobotStatePackageTypes.MasterboardData, RobotPackageType.MasterboardData);
            //string Doutput = ABC[(int)MasterboardData.digitalOutputBits];

            string Out_urscript = "'\ndef Scriptfun():\nend\nScriptfun\n'";
            string add_urscript = "";
            for (int i=0; i<dataGridView1.RowCount-1; i++)
            {
                add_urscript = string.Format("movel(p[{0},{1},{2},{3},{4},{5}])", dataGridView1.Rows[i].Cells[1].Value, dataGridView1.Rows[i].Cells[2].Value, dataGridView1.Rows[i].Cells[3].Value, dataGridView1.Rows[i].Cells[4].Value, dataGridView1.Rows[i].Cells[5].Value, dataGridView1.Rows[i].Cells[6].Value);
                Out_urscript = scriptgenerater(Out_urscript, add_urscript);
                add_urscript = string.Format("sleep(2)");
                Out_urscript = scriptgenerater(Out_urscript, add_urscript);
            }
            // Encode the data string into a byte array.  
            //add_urscript = string.Format("movel(p[{0},{1},{2},{3},{4},{5}])", dataGridView1.Rows[1].Cells[1].Value, dataGridView1.Rows[1].Cells[2].Value, dataGridView1.Rows[1].Cells[3].Value, dataGridView1.Rows[1].Cells[4].Value, dataGridView1.Rows[1].Cells[5].Value, dataGridView1.Rows[1].Cells[6].Value);
            //Out_urscript = scriptgenerater(Out_urscript, add_urscript);


            //string urscript = string.Format("'\ndef move():\nmovel(p[{0},{1},{2},{3},{4},{5}])\nsleep(2)\nmovel(p[{6},{7},{8},{9},{10},{11}])\nsleep(2)\nmovel(p[{12},{13},{14},{15},{16},{17}])\nend\nmove()\n'", dataGridView1.Rows[0].Cells[1].Value, dataGridView1.Rows[0].Cells[2].Value, dataGridView1.Rows[0].Cells[3].Value, dataGridView1.Rows[0].Cells[4].Value, dataGridView1.Rows[0].Cells[5].Value, dataGridView1.Rows[0].Cells[6].Value, dataGridView1.Rows[1].Cells[1].Value, dataGridView1.Rows[1].Cells[2].Value, dataGridView1.Rows[1].Cells[3].Value, dataGridView1.Rows[1].Cells[4].Value, dataGridView1.Rows[1].Cells[5].Value, dataGridView1.Rows[1].Cells[6].Value, dataGridView1.Rows[2].Cells[1].Value, dataGridView1.Rows[2].Cells[2].Value, dataGridView1.Rows[2].Cells[3].Value, dataGridView1.Rows[2].Cells[4].Value, dataGridView1.Rows[2].Cells[5].Value, dataGridView1.Rows[2].Cells[6].Value);
            byte[] msg = Encoding.ASCII.GetBytes(Out_urscript);

            // Send the data through the socket.  
            int bytesSent = client.Send(msg, msg.Length, SocketFlags.None);

            //Receive the response from the remote device.  
            //socket_client_restart();


            richTextBox_state.Text = richTextBox_state.Text + "\rSend = " + System.Text.Encoding.UTF8.GetString(msg);
        }

        private string scriptgenerater(string s,string URscript)
        {
            int findend = s.IndexOf("end");
            s = s.Substring(0,s.IndexOf("end"));
            return s+URscript+"\nend\nScriptfun()\n'";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            byte[] msg = Encoding.ASCII.GetBytes("power off\n");
            dashboardcontrol(msg);
        }
        private void button4_Click(object sender, EventArgs e)
        {
            byte[] msg = Encoding.ASCII.GetBytes("power on\n");
            dashboardcontrol(msg);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            byte[] msg = Encoding.ASCII.GetBytes("brake release\n");
            //msg = msg.Reverse().ToArray();
            dashboardcontrol(msg); 
        }
        private void dashboardcontrol(byte[] msg)
        {
            // Connect to a remote device.  
            try
            {
                // Establish the remote endpoint for the socket.  
                // This example uses port 11000 on the local computer.  
                IPAddress ipAddress = IPAddress.Parse(textbox_IPaddress.Text);
                IPEndPoint remoteEP = new IPEndPoint(ipAddress, Int32.Parse("29999"));
                client.NoDelay = true;

                //Connect the socket to the remote endpoint. Catch any errors.  
                try
                {
                    dashboard.ReceiveTimeout = -1;
                    dashboard.Connect(remoteEP);
                    int bytesSent = client.Send(msg, msg.Length, SocketFlags.None);


                    richTextBox_state.Text = richTextBox_state.Text + "\rSend = " + System.Text.Encoding.UTF8.GetString(msg);
                    Thread.Sleep(40);
                    dashboard.Shutdown(SocketShutdown.Both);
                    dashboard.Dispose();
                    dashboard.Close();
                    dashboard = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                }
                catch (ArgumentNullException ane)
                {
                    richTextBox_state.Text = "ArgumentNullException : " + ane.ToString();
                    button_Connect.Enabled = true;
                    label_connect_state.Text = "Disconnected";
                }
                catch (SocketException se)
                {
                    richTextBox_state.Text = "SocketException : " + se.ToString();
                    button_Connect.Enabled = true;
                    label_connect_state.Text = "Disconnected";
                }
                catch (Exception e2)
                {
                    richTextBox_state.Text = "Unexpected exception : " + e2.ToString();
                    button_Connect.Enabled = true;
                    label_connect_state.Text = "Disconnected";
                }
            }
            catch (Exception e2)
            {
                richTextBox_state.Text = e2.ToString();
                button_Connect.Enabled = true;
            }
        }
    }
}
