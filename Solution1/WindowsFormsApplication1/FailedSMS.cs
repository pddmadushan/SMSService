using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApplication1;
using XtreamDataAccess;

namespace GYMSY_SMSSender
{
    public partial class FailedSMS : Form
    {
        public FailedSMS()
        {
            InitializeComponent();
            GetSMS();
        }

        private void GetSMS()
        {
            try
            {
                SMSDA _clsSMS = new SMSDA();
                System.Data.DataTable table = _clsSMS.GetFailedSMS().Tables[0];
                dataGridSMS.AutoGenerateColumns = false;
                dataGridSMS.DataSource = table;
            
            }
            catch (Exception ex)
            {
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var confirmResult = MessageBox.Show("Are you sure that you want to delete all the failed SMS in this batch?", "Confirmation", MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.Yes)
                {
                    try
                    {
                        DataTable dt_SMS = new DataTable("dt_SMS");
                        dt_SMS.Columns.Add("INBOX_ID", System.Type.GetType("System.Int32"));
                        dt_SMS.Columns.Add("STD_ID", System.Type.GetType("System.Int32"));

                        foreach (DataGridViewRow row in dataGridSMS.Rows)
                        {
                            string checkboxValue = row.Cells[0].Value.ToString();
                            Int32 IndexValue = Int32.Parse(row.Cells[1].Value.ToString());
                            Int32 StudentId = Int32.Parse(row.Cells[2].Value.ToString());

                            DataRow dr = dt_SMS.NewRow();
                            dr["INBOX_ID"] = IndexValue;
                            dr["STD_ID"] = StudentId;
                            dt_SMS.Rows.Add(dr);
                        }

                        if (dt_SMS.Rows.Count > 0)
                        {
                            SMSDA _clsSMS = new SMSDA();
                            _clsSMS.DeleteFaliedSMS(dt_SMS);
                            GetSMS();
                        }

                    }
                    catch (Exception ex)
                    {
                        LogFile logger = new LogFile();
                        logger.MyLogFile(ex);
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
                DataTable dt_SMS = new DataTable("dt_SMS");
                dt_SMS.Columns.Add("INBOX_ID", System.Type.GetType("System.Int32"));
                dt_SMS.Columns.Add("STD_ID", System.Type.GetType("System.Int32"));

                foreach (DataGridViewRow row in dataGridSMS.Rows)
                {
                    string checkboxValue = row.Cells[0].Value.ToString();
                    Int32 IndexValue = Int32.Parse(row.Cells[1].Value.ToString());
                    Int32 StudentId = Int32.Parse(row.Cells[2].Value.ToString());

                    if (checkboxValue == "1")
                    {
                        DataRow dr = dt_SMS.NewRow();
                        dr["INBOX_ID"] = IndexValue;
                        dr["STD_ID"] = StudentId;
                        dt_SMS.Rows.Add(dr);
                    }
                }

                if (dt_SMS.Rows.Count > 0)
                {
                    SMSDA _clsSMS = new SMSDA();
                    _clsSMS.DeleteFaliedSMS(dt_SMS);
                    GetSMS();
                }

            }
            catch (Exception ex)
            {
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt_SMS = new DataTable("dt_SMS");
                dt_SMS.Columns.Add("INBOX_ID", System.Type.GetType("System.Int32"));
                dt_SMS.Columns.Add("STD_ID", System.Type.GetType("System.Int32"));

                foreach (DataGridViewRow row in dataGridSMS.Rows)
                {
                    string checkboxValue = row.Cells[0].Value.ToString();
                    Int32 IndexValue = Int32.Parse(row.Cells[1].Value.ToString());
                    Int32 StudentId = Int32.Parse(row.Cells[2].Value.ToString());

                    if (checkboxValue == "1")
                    {
                        DataRow dr = dt_SMS.NewRow();
                        dr["INBOX_ID"] = IndexValue;
                        dr["STD_ID"] = StudentId;
                        dt_SMS.Rows.Add(dr);
                    }
                }

                if (dt_SMS.Rows.Count > 0)
                {
                    SMSDA _clsSMS = new SMSDA();
                    _clsSMS.ResendFaliedSMS(dt_SMS);
                    GetSMS();
                }

            }
            catch (Exception ex)
            {
                LogFile logger = new LogFile();
                logger.MyLogFile(ex);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                var confirmResult = MessageBox.Show("Are you sure that you want to resend all failed SMS in this batch?", "Confirmation", MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.Yes)
                {
                    try
                    {
                        DataTable dt_SMS = new DataTable("dt_SMS");
                        dt_SMS.Columns.Add("INBOX_ID", System.Type.GetType("System.Int32"));
                        dt_SMS.Columns.Add("STD_ID", System.Type.GetType("System.Int32"));

                        foreach (DataGridViewRow row in dataGridSMS.Rows)
                        {
                            string checkboxValue = row.Cells[0].Value.ToString();
                            Int32 IndexValue = Int32.Parse(row.Cells[1].Value.ToString());
                            Int32 StudentId = Int32.Parse(row.Cells[2].Value.ToString());

                            DataRow dr = dt_SMS.NewRow();
                            dr["INBOX_ID"] = IndexValue;
                            dr["STD_ID"] = StudentId;
                            dt_SMS.Rows.Add(dr);
                        }

                        if (dt_SMS.Rows.Count > 0)
                        {
                            SMSDA _clsSMS = new SMSDA();
                            _clsSMS.ResendFaliedSMS(dt_SMS);
                            GetSMS();
                        }

                    }
                    catch (Exception ex)
                    {
                        LogFile logger = new LogFile();
                        logger.MyLogFile(ex);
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
