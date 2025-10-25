using GsmComm.GsmCommunication;
using GYMSY_SMSSender;
using SMSPDULib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Management;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Websms.lk;
using XtreamDataAccess;

namespace WindowsFormsApplication1
{
    public partial class LISMS : Form
    {
        private static string _portName = null;
        private static string _DeviseName = null;
        private string apiClient = System.Configuration.ConfigurationManager.AppSettings.Get("apiClient").ToString();

        private static Int32 smsBaudRate;
        private static Int32 smsTimeout;
        System.Timers.Timer _timer; // From System.Timers

        //private GsmCommMain comm;

        public LISMS()
        {
            //UpdateDethSMS();
            InitializeComponent();  


            Int32 smsInteval = Int32.Parse(System.Configuration.ConfigurationManager.AppSettings.Get("SMSJobTriggerInterval").ToString());
            _DeviseName = System.Configuration.ConfigurationManager.AppSettings.Get("DeviceDescription").ToString();
            smsBaudRate = Int32.Parse(System.Configuration.ConfigurationManager.AppSettings.Get("baudRate_Speed").ToString());
            smsTimeout = Int32.Parse(System.Configuration.ConfigurationManager.AppSettings.Get("CommunicationTimeout").ToString());
            string portName = System.Configuration.ConfigurationManager.AppSettings.Get("COMPORT").ToString();

            try
            {    
                setQuqueSMS();
                if (_DeviseName != "")
                {
                    if (portName == "")
                    {
                        DeviceValidator();
                    }
                    else
                    {
                        _portName = portName;
                    }

                    if (_portName != null)
                    {
                        if (!CheckDongleisConnected())
                        {
                            MessageBox.Show("Unable to Open SMS port " + _portName + "Please restart the application for dongle SMS.");
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);
            }
            finally
            {
                _timer = new System.Timers.Timer(smsInteval * 1000);
                _timer.Elapsed += new System.Timers.ElapsedEventHandler(SMStimer_Tick);
                _timer.Enabled = true;
            }
           
        }

        private async void LISMS_Load(object sender, EventArgs e)
        {
            if (apiClient == "Newsletters")
            {
                Websmslk sms = new Websmslk();
                String balance = sms.CheckBalance(true);
                Double balanceAmt = GetBalance(balance);
                setWEBMessage("SMS Gateway Available Balance " + balanceAmt.ToString());
            }
            else
            {
                eSmsDialoglk sms = new eSmsDialoglk();
                string balance = await sms.CheckBalance();
                setWEBMessage("Wallet Balance: " + balance);               
            }
        }
        private void UpdateDethSMS()
        {
            try
            {
                SMSDA _clsSMS = new SMSDA();
                _clsSMS.UpdateDeathSMS();
            }
            catch (Exception ex)
            {
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);
            }
        }
        private void setQuqueSMS()
        {
            try
            {
                SMSDA _clsSMS = new SMSDA();
                DataSet returnValue = _clsSMS.GetPendingSMS();
                String smsQuesText  = "Updating...";
                if (returnValue.Tables[0].Rows.Count > 0)
                {
                    smsQuesText = "Total SMS to be sent: " + returnValue.Tables[0].Rows[0][0].ToString();
                }

                if (lblSMSQuque.InvokeRequired)
                {
                    lblSMSQuque.Invoke(new MethodInvoker(delegate
                    {
                        lblSMSQuque.Text = smsQuesText;
                    }));
                }
                else
                {
                    lblSMSQuque.Text = smsQuesText;
                }

            }
            catch (Exception ex)
            {
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);
                MessageBox.Show(ex.Message);
            }
        }

        private async void SMStimer_Tick(object sender, System.Timers.ElapsedEventArgs e)
        {
            try
            {      
                SMSDA _clsSMS = new SMSDA();
                DataSet returnValue = _clsSMS.getSMSQuque();
                Int32 totalRecordCount = 0;

                if (returnValue.Tables[0].Rows.Count>0)
                    totalRecordCount = Int32.Parse(returnValue.Tables[0].Rows.Count.ToString());

                if (returnValue.Tables[1].Rows.Count > 0)
                    totalRecordCount = totalRecordCount + Int32.Parse(returnValue.Tables[1].Rows.Count.ToString());

                string smsQuesText = "";
                if (returnValue.Tables[2].Rows.Count > 0)
                {
                    smsQuesText = "Total SMS to be sent: " + returnValue.Tables[2].Rows[0][0].ToString();
                }

                if (lblSMSQuque.InvokeRequired)
                {
                    lblSMSQuque.Invoke(new MethodInvoker(delegate
                    {
                        lblSMSQuque.Text = smsQuesText;
                    }));
                }
                else
                {
                    lblSMSQuque.Text = smsQuesText;
                }

                if (totalRecordCount > 0)
                {
                    if (_portName != null)
                    {
                        DataTable dt = returnValue.Tables[1];
                        if (dt.Rows.Count > 0)
                        {
                            Thread thread = new Thread(ProcessSMS);
                            thread.Start(dt);
                        }
                    }

                    DataTable dt1 = returnValue.Tables[1];
                    if (dt1.Rows.Count > 0)
                    {
                        Thread thread;
                        if (apiClient == "Newsletters")
                        {
                            thread = new Thread(WebSMSlk);
                            thread.Start(dt1);
                        }
                        else
                        {
                            dialogSMSlk(dt1);
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);
            }
        }

        private void ProcessSMS(object table)
        {
            try
            {                
                DataTable dt = (DataTable)table;
                GsmCommMain comm = new GsmCommMain(_portName, smsBaudRate, smsTimeout);
                comm.Open();
                setLableMessage("Send sms service started." + _DeviseName + "[" + _portName + "]");
                foreach (DataRow SmsStudentRecord in dt.Rows)
                {   
                    StartSendSMSJob(comm,new object[] { SmsStudentRecord["INBOX_ID"].ToString(), SmsStudentRecord["STD_ID"].ToString(), SmsStudentRecord["TELEPHONE_NO"].ToString(), SmsStudentRecord["CLS_MESSAGE"].ToString() });
                }
                comm.Close();
                Thread.Sleep(10);
            }
            catch (Exception ex)
            {
                if (ex.Source == "GSMCommunication")
                {
                    setLableMessage(ex.Message);
                }
                else
                {
                    LogFile logger = new LogFile();
                    logger.MyLogFile(ex);
                }
            }
        }

        private void WebSMSlk(object table)
        {
            try
            {
                Websmslk sms = new Websmslk();
                String balance = sms.CheckBalance(true);
                Double balanceAmt = GetBalance(balance);

                if (balanceAmt > 10)
                {
                    DataTable dt = (DataTable)table;
                    SMSDA _clsSMS = new SMSDA();

                    foreach (DataRow SmsStudentRecord in dt.Rows)
                    {
                        string inboxID = SmsStudentRecord["INBOX_ID"].ToString();
                        string studentID = SmsStudentRecord["STD_ID"].ToString();
                        string mobile = SmsStudentRecord["TELEPHONE_NO"].ToString();
                        string clsmessage = SmsStudentRecord["CLS_MESSAGE"].ToString();

                        sms.setMsgType("sms"); // Set Message Type
                        String status = sms.SendMessage(mobile, clsmessage); // Send Message 
                        Boolean success = GetStatus(status);

                        if (success)
                        {
                            _clsSMS.UpdateSMSStatus(Int32.Parse(inboxID), Int32.Parse(studentID), 1);
                        }
                        else
                        {
                            setWEBMessage("SMS Gateway Error " + status);
                            return;
                        }
                    }
                    Thread.Sleep(10);
                }
                setWEBMessage("SMS Gateway Available Balance " + balanceAmt.ToString());
            }
            catch (Exception ex)
            {
                setWEBMessage(ex.Message);
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);  
            }
        }

        private async void dialogSMSlk(object table)
        {
            try
            {
                eSmsDialoglk sms = new eSmsDialoglk();
                string balance = await sms.CheckBalance();
                DataTable dt = (DataTable)table;

                if (double.Parse(balance) > dt.Rows.Count)
                {                    
                    SMSDA _clsSMS = new SMSDA();
                    foreach (DataRow SmsStudentRecord in dt.Rows)
                    {
                        string inboxID = SmsStudentRecord["INBOX_ID"].ToString();
                        string studentID = SmsStudentRecord["STD_ID"].ToString();
                        string mobile = SmsStudentRecord["TELEPHONE_NO"].ToString();
                        string clsmessage = SmsStudentRecord["CLS_MESSAGE"].ToString();

                        String status = await sms.SendMessageAsync(mobile,clsmessage);
                        if (status == "1")
                        {
                            _clsSMS.UpdateSMSStatus(Int32.Parse(inboxID), Int32.Parse(studentID), 1);
                        }
                        else
                        {
                            setLableMessage("Error: " + status);
                        }
                    }
                    Thread.Sleep(10);
                    balance = await sms.CheckBalance();
                    setLableMessage("Wallet Balance: " + balance);
                }
                else
                {
                    setLableMessage("Wallet Balance :" + balance + " Required Balance: " + dt.Rows.Count.ToString());
                }               
            }
            catch (Exception ex)
            {
                lblMasg.Text = ex.Message;
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);
            }
        }

        private Double GetBalance(String balanceJSON)
        {
            double returnValue = 0;
            try
            {
                string cleanString = balanceJSON.Replace("/", "");
                cleanString = balanceJSON.Replace('"', ':');
                string[] subs = cleanString.Split(':');
                if (subs[1].ToString() == "balance")
                {
                    returnValue = double.Parse(subs[4].ToString());
                }
            }
            catch (Exception ex)
            {
                setWEBMessage(ex.Message);
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);
            }

            return returnValue;

        }
        private Boolean GetStatus(String balanceJSON)
        {
            Boolean returnValue = false;
            try
            {
                string cleanString = balanceJSON.Replace("/", "");
                cleanString = balanceJSON.Replace('"', ':');
                string[] subs = cleanString.Split(':');
                if (subs[6].ToString() == "status")
                {
                    if(subs[9].ToString()== "queued")
                            returnValue = true ;
                }
            }
            catch (Exception ex)
            {
                setWEBMessage(ex.Message);
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);
            }

            return returnValue;

        }

        private void StartSendSMSJob(GsmCommMain comm,Object SmsData)
        {
            try
            {
                //if (comm != null)
                //{
                if (comm.IsOpen())
                {
                    object[] array = SmsData as object[];
                    Int32 inboxID = Int32.Parse(array[0].ToString());
                    Int32 studentID = Int32.Parse(array[1].ToString());
                    string TelephoneNumber = array[2].ToString();
                    string textMessage = array[3].ToString();

                    bool result = sendSMSGSM(comm, TelephoneNumber, textMessage);
                    Int32 messageStatus;
                    if (result)
                    {
                        messageStatus = 1;
                    }
                    else
                    {
                        messageStatus = 2;
                    }

                    SMSDA _clsSMS = new SMSDA();
                    _clsSMS.UpdateSMSStatus(inboxID, studentID, messageStatus);
                }
                //}
            }
            catch (Exception ex)
            {
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);
            }
        }

        public bool sendSMSGSM(GsmCommMain comm,string phoneNumber, string messageText)
        {
            Boolean retValue = false;

            try
            {
                SMS sms = new SMS();
                sms.Direction = SMSDirection.Submited;
                sms.Flash = false;
                sms.PhoneNumber = phoneNumber;
                string txtMessage = messageText;

                bool hasUnicode;
                Int32 maxlenght;
                hasUnicode = ContainsUnicodeCharacter(txtMessage);

                if (hasUnicode)
                {
                    maxlenght = 70;
                    sms.MessageEncoding = SMS.SMSEncoding.UCS2;
                }
                else
                {
                    sms.MessageEncoding = SMS.SMSEncoding._7bit;
                    maxlenght = 160;
                }

                sms.Message = txtMessage;
                //now check for multipart sms
                string[] messagesParts;
                if (txtMessage.Length > maxlenght)
                {
                    messagesParts = sms.ComposeLongSMS();
                }
                else
                {
                    string[] singleMess = { "" };
                    singleMess[0] = sms.Compose();
                    messagesParts = singleMess;
                }
                comm.SendMessagesCustomized(messagesParts);
                retValue = true;

            }
            catch (Exception ex)
            {
                if (ex.Source == "GSMCommunication")
                {
                    setLableMessage(ex.Message);
                }
                else
                {
                    LogFile logger = new LogFile();
                    logger.MyLogFile(ex);
                }
            }
            return retValue;
        }

        public bool ContainsUnicodeCharacter(string input)
        {
            const int MaxAnsiCode = 255;

            return input.Any(c => c > MaxAnsiCode);
        }

        public bool OpenPort()
        {
            Boolean retValue = false;
            try
            {
                //comm = new GsmCommMain(_portName, smsBaudRate, smsTimeout);
                //comm.Open();

                GsmCommMain comm = new GsmCommMain(_portName, smsBaudRate, smsTimeout);
                comm.Open();
                Thread.Sleep(100);
                comm.Close();
                Thread.Sleep(100);
                retValue = true;
            }
            catch (Exception ex)
            {
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);
            }
            return retValue;
        }


        private bool CheckDongleisConnected()
        {
            Boolean retValue = false;
            try
            {
                if (OpenPort())
                {
                    setLableMessage("Send sms service started." + _DeviseName + " [" + _portName + "]");
                    retValue = true;
                }
                else
                {
                    setLableMessage("Unable to Open SMS port " + _portName + ".Please restart the application");
                }                
            }
            catch (Exception ex)
            {
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);
            }
            return retValue;
        }

        private void LISMS_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                //if (comm.IsOpen())
                //{
                //    comm.Close();
                //}
                this.Dispose();
            }
            catch (Exception ex)
            {
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);
            }
        }

        private void DeviceValidator()
        {
            try
            {
                string ModemName = string.Empty;
                _portName = null;
                ManagementObjectSearcher searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_POTSModem");
                foreach (ManagementObject queryObj in searcher.Get())
                {
                    ModemName = queryObj["Description"].ToString();
                    if (ModemName == _DeviseName)
                    {
                        _portName = queryObj["AttachedTo"].ToString();
                        //Console.WriteLine("Description : {0}", queryObj["Description"]);
                        //Console.WriteLine("ProviderName : {0}", queryObj["ProviderName"]);
                        //Console.WriteLine("AttachedTo : {0}", queryObj["AttachedTo"]);
                        //Console.WriteLine("MaxBaudRateToSerialPort : {0}", queryObj["MaxBaudRateToSerialPort"]);
                        //Console.WriteLine("Status : {0}", queryObj["Status"]);
                    }
                    else
                    {
                        LogFile logger = new LogFile();
                        logger.MyLogFile(new Exception("DeviceDescription should be - " + ModemName));
                    }
                }

                if (_portName == null)
                {
                    setLableMessage("Device is not ready to use.Please check the device and Log!");
                }
            }
            catch (Exception ex)
            {
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (_portName != null)
                {
                    if (OpenPort())
                    {
                        setLableMessage("Send sms service started." + _DeviseName + "[" + _portName + "]");
                    }
                    else
                    {
                        setLableMessage("Unable to Open SMS port " + _portName + ".");
                        MessageBox.Show("Unable to Open SMS port " + _portName + ".");
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);
            }
        }


        private void setLableMessage(string messageLable)
        {
            try
            {
                if (lblMasg.InvokeRequired)
                {
                    lblMasg.Invoke(new MethodInvoker(delegate
                    {
                        lblMasg.Text = messageLable;
                    }));
                }
                else
                {
                    lblMasg.Text = messageLable;
                }
            }
            catch (Exception ex)
            {
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);
            }
        }

        private void setWEBMessage(string messageLable)
        {
            try
            {
                if (lblDomainMessage.InvokeRequired)
                {
                    lblDomainMessage.Invoke(new MethodInvoker(delegate
                    {
                        lblDomainMessage.Text = messageLable;
                    }));
                }
                else
                {
                    lblDomainMessage.Text = messageLable;
                }
            }
            catch (Exception ex)
            {
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);
            }
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            try {
                using (PendinSMS form = new PendinSMS())
                {
                    if (_timer !=null)
                    {
                        _timer.Enabled = false;
                    }

                    form.ShowDialog(this);
                    setQuqueSMS();
                    if (_timer != null)
                    {
                        _timer.Enabled = true;
                    }
                } 
            }
            catch (Exception ex)
            {
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);
            }            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                using (FailedSMS form = new FailedSMS())
                {
                    if (_timer != null)
                    {
                        _timer.Enabled = false;
                    }

                    form.ShowDialog(this);
                    setQuqueSMS();
                    if (_timer != null)
                    {
                        _timer.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);
            }   
        }
    }
}
