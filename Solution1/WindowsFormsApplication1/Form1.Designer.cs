namespace WindowsFormsApplication1
{
    partial class LISMS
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LISMS));
            this.lblMasg = new System.Windows.Forms.Label();
            this.lblSMSQuque = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.lblDomainMessage = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblMasg
            // 
            this.lblMasg.AutoSize = true;
            this.lblMasg.BackColor = System.Drawing.Color.Transparent;
            this.lblMasg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMasg.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMasg.ForeColor = System.Drawing.SystemColors.Info;
            this.lblMasg.Location = new System.Drawing.Point(12, 50);
            this.lblMasg.Name = "lblMasg";
            this.lblMasg.Size = new System.Drawing.Size(16, 15);
            this.lblMasg.TabIndex = 0;
            this.lblMasg.Text = "";
            // 
            // lblSMSQuque
            // 
            this.lblSMSQuque.AutoSize = true;
            this.lblSMSQuque.BackColor = System.Drawing.Color.Transparent;
            this.lblSMSQuque.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSMSQuque.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.lblSMSQuque.Location = new System.Drawing.Point(14, 110);
            this.lblSMSQuque.Name = "lblSMSQuque";
            this.lblSMSQuque.Size = new System.Drawing.Size(14, 13);
            this.lblSMSQuque.TabIndex = 1;
            this.lblSMSQuque.Text = "0";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(5, 396);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(139, 25);
            this.button1.TabIndex = 2;
            this.button1.Text = "Open Pending SMS";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(148, 396);
            this.button2.Margin = new System.Windows.Forms.Padding(2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(139, 25);
            this.button2.TabIndex = 3;
            this.button2.Text = "Checked failed SMS";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // lblDomainMessage
            // 
            this.lblDomainMessage.AutoSize = true;
            this.lblDomainMessage.BackColor = System.Drawing.Color.Transparent;
            this.lblDomainMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDomainMessage.ForeColor = System.Drawing.Color.Yellow;
            this.lblDomainMessage.Location = new System.Drawing.Point(14, 80);
            this.lblDomainMessage.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDomainMessage.Name = "lblDomainMessage";
            this.lblDomainMessage.Size = new System.Drawing.Size(0, 13);
            this.lblDomainMessage.TabIndex = 4;
            // 
            // LISMS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::GYMSY_SMSSender.Properties.Resources.sms_scams;
            this.ClientSize = new System.Drawing.Size(890, 428);
            this.Controls.Add(this.lblDomainMessage);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblSMSQuque);
            this.Controls.Add(this.lblMasg);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "LISMS";
            this.Text = "GYMSY-SMS-API";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.LISMS_FormClosed);
            this.Load += new System.EventHandler(this.LISMS_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMasg;
        private System.Windows.Forms.Label lblSMSQuque;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label lblDomainMessage;
    }
}

