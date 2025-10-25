namespace GYMSY_SMSSender
{
    partial class FailedSMS
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.dataGridSMS = new System.Windows.Forms.DataGridView();
            this.Column4 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.INBOX_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.STD_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.STD_INITIALS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TELEPHONE_NO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CLS_MESSAGE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridSMS)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(555, 3);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(187, 34);
            this.button1.TabIndex = 1;
            this.button1.Text = "Delete All SMS";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(362, 3);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(188, 34);
            this.button2.TabIndex = 2;
            this.button2.Text = "Delete Selected SMS";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(1037, 3);
            this.button3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(72, 33);
            this.button3.TabIndex = 3;
            this.button3.Text = "Close";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // dataGridSMS
            // 
            this.dataGridSMS.AllowUserToAddRows = false;
            this.dataGridSMS.BackgroundColor = System.Drawing.Color.AliceBlue;
            this.dataGridSMS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridSMS.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column4,
            this.INBOX_ID,
            this.STD_ID,
            this.STD_INITIALS,
            this.TELEPHONE_NO,
            this.CLS_MESSAGE});
            this.dataGridSMS.DataBindings.Add(new System.Windows.Forms.Binding("RowHeadersVisible", global::GYMSY_SMSSender.Properties.Settings.Default, "a", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.dataGridSMS.Location = new System.Drawing.Point(3, 43);
            this.dataGridSMS.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridSMS.Name = "dataGridSMS";
            this.dataGridSMS.RowHeadersVisible = global::GYMSY_SMSSender.Properties.Settings.Default.a;
            this.dataGridSMS.RowTemplate.Height = 24;
            this.dataGridSMS.Size = new System.Drawing.Size(1107, 420);
            this.dataGridSMS.TabIndex = 0;
            // 
            // Column4
            // 
            this.Column4.DataPropertyName = "UNCHEK_FLG";
            this.Column4.FalseValue = "0";
            this.Column4.HeaderText = "";
            this.Column4.Name = "Column4";
            this.Column4.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column4.TrueValue = "1";
            this.Column4.Width = 30;
            // 
            // INBOX_ID
            // 
            this.INBOX_ID.DataPropertyName = "INBOX_ID";
            this.INBOX_ID.HeaderText = "Batch";
            this.INBOX_ID.Name = "INBOX_ID";
            this.INBOX_ID.Width = 50;
            // 
            // STD_ID
            // 
            this.STD_ID.DataPropertyName = "STD_ID";
            this.STD_ID.HeaderText = "STD_ID";
            this.STD_ID.Name = "STD_ID";
            this.STD_ID.Visible = false;
            // 
            // STD_INITIALS
            // 
            this.STD_INITIALS.DataPropertyName = "STD_INITIALS";
            this.STD_INITIALS.HeaderText = "Name";
            this.STD_INITIALS.Name = "STD_INITIALS";
            this.STD_INITIALS.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.STD_INITIALS.Width = 200;
            // 
            // TELEPHONE_NO
            // 
            this.TELEPHONE_NO.DataPropertyName = "TELEPHONE_NO";
            this.TELEPHONE_NO.HeaderText = "Tel";
            this.TELEPHONE_NO.Name = "TELEPHONE_NO";
            this.TELEPHONE_NO.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // CLS_MESSAGE
            // 
            this.CLS_MESSAGE.DataPropertyName = "CLS_MESSAGE";
            this.CLS_MESSAGE.HeaderText = "SMS";
            this.CLS_MESSAGE.Name = "CLS_MESSAGE";
            this.CLS_MESSAGE.Width = 450;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(3, 3);
            this.button4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(188, 34);
            this.button4.TabIndex = 4;
            this.button4.Text = "Resend Selected SMS";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(196, 3);
            this.button5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(141, 34);
            this.button5.TabIndex = 5;
            this.button5.Text = "Resend All SMS";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // FailedSMS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1112, 462);
            this.ControlBox = false;
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dataGridSMS);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FailedSMS";
            this.Text = "PendinSMS";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridSMS)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.DataGridView dataGridSMS;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn INBOX_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn STD_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn STD_INITIALS;
        private System.Windows.Forms.DataGridViewTextBoxColumn TELEPHONE_NO;
        private System.Windows.Forms.DataGridViewTextBoxColumn CLS_MESSAGE;
    }
}