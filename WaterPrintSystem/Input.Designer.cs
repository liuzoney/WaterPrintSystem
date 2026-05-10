namespace WaterPrintSystem
{
    partial class Input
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
            BtnPrint = new Button();
            BtnClose = new Button();
            label1 = new Label();
            tbcode = new TextBox();
            label2 = new Label();
            tbname = new TextBox();
            label3 = new Label();
            tbdate = new TextBox();
            label4 = new Label();
            tbserial = new TextBox();
            label5 = new Label();
            tbnote = new TextBox();
            label6 = new Label();
            tbnow = new TextBox();
            label7 = new Label();
            tblast = new TextBox();
            label8 = new Label();
            tbconsumption = new TextBox();
            label9 = new Label();
            tbwastage = new TextBox();
            label10 = new Label();
            tbtotal = new TextBox();
            label11 = new Label();
            tbprice = new TextBox();
            label12 = new Label();
            tbamount = new TextBox();
            label13 = new Label();
            tbreal = new TextBox();
            label14 = new Label();
            tbrealchn = new TextBox();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            SuspendLayout();
            // 
            // BtnPrint
            // 
            BtnPrint.Location = new Point(916, 52);
            BtnPrint.Name = "BtnPrint";
            BtnPrint.Size = new Size(113, 55);
            BtnPrint.TabIndex = 2;
            BtnPrint.Text = "打印";
            BtnPrint.UseVisualStyleBackColor = true;
            BtnPrint.Click += BtnPrint_Click;
            // 
            // BtnClose
            // 
            BtnClose.Location = new Point(916, 177);
            BtnClose.Name = "BtnClose";
            BtnClose.Size = new Size(113, 55);
            BtnClose.TabIndex = 3;
            BtnClose.Text = "关闭";
            BtnClose.UseVisualStyleBackColor = true;
            BtnClose.Visible = false;
            BtnClose.Click += BtnClose_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(54, 51);
            label1.Name = "label1";
            label1.Size = new Size(74, 21);
            label1.TabIndex = 5;
            label1.Text = "用户编号";
            // 
            // tbcode
            // 
            tbcode.Location = new Point(145, 51);
            tbcode.Name = "tbcode";
            tbcode.Size = new Size(242, 28);
            tbcode.TabIndex = 0;
            tbcode.TextChanged += tbcode_TextChanged;
            tbcode.KeyPress += tbcode_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(54, 109);
            label2.Name = "label2";
            label2.Size = new Size(74, 21);
            label2.TabIndex = 5;
            label2.Text = "用户姓名";
            // 
            // tbname
            // 
            tbname.Location = new Point(145, 109);
            tbname.Name = "tbname";
            tbname.PlaceholderText = "如果用户名不存在，请设置";
            tbname.ReadOnly = true;
            tbname.Size = new Size(242, 28);
            tbname.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(54, 170);
            label3.Name = "label3";
            label3.Size = new Size(74, 21);
            label3.TabIndex = 5;
            label3.Text = "抄表日期";
            // 
            // tbdate
            // 
            tbdate.Location = new Point(145, 170);
            tbdate.Name = "tbdate";
            tbdate.ReadOnly = true;
            tbdate.Size = new Size(242, 28);
            tbdate.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(70, 229);
            label4.Name = "label4";
            label4.Size = new Size(58, 21);
            label4.TabIndex = 5;
            label4.Text = "单据号";
            // 
            // tbserial
            // 
            tbserial.Location = new Point(145, 229);
            tbserial.Name = "tbserial";
            tbserial.ReadOnly = true;
            tbserial.Size = new Size(242, 28);
            tbserial.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(86, 330);
            label5.Name = "label5";
            label5.Size = new Size(42, 21);
            label5.TabIndex = 5;
            label5.Text = "备注";
            // 
            // tbnote
            // 
            tbnote.Location = new Point(145, 272);
            tbnote.Multiline = true;
            tbnote.Name = "tbnote";
            tbnote.Size = new Size(242, 144);
            tbnote.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(473, 53);
            label6.Name = "label6";
            label6.Size = new Size(74, 21);
            label6.TabIndex = 5;
            label6.Text = "本月抄表";
            // 
            // tbnow
            // 
            tbnow.Location = new Point(564, 52);
            tbnow.Name = "tbnow";
            tbnow.Size = new Size(242, 28);
            tbnow.TabIndex = 1;
            tbnow.TextChanged += tbnow_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(473, 111);
            label7.Name = "label7";
            label7.Size = new Size(74, 21);
            label7.TabIndex = 5;
            label7.Text = "上月抄表";
            // 
            // tblast
            // 
            tblast.Location = new Point(564, 110);
            tblast.Name = "tblast";
            tblast.Size = new Size(242, 28);
            tblast.TabIndex = 4;
            tblast.TextChanged += tblast_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(473, 172);
            label8.Name = "label8";
            label8.Size = new Size(74, 21);
            label8.TabIndex = 5;
            label8.Text = "抄表用量";
            // 
            // tbconsumption
            // 
            tbconsumption.Location = new Point(564, 171);
            tbconsumption.Name = "tbconsumption";
            tbconsumption.ReadOnly = true;
            tbconsumption.Size = new Size(242, 28);
            tbconsumption.TabIndex = 4;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(466, 231);
            label9.Name = "label9";
            label9.Size = new Size(81, 21);
            label9.TabIndex = 5;
            label9.Text = "公摊/损耗";
            // 
            // tbwastage
            // 
            tbwastage.Location = new Point(564, 230);
            tbwastage.Name = "tbwastage";
            tbwastage.Size = new Size(242, 28);
            tbwastage.TabIndex = 4;
            tbwastage.TextChanged += tbwastage_TextChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(473, 289);
            label10.Name = "label10";
            label10.Size = new Size(74, 21);
            label10.TabIndex = 5;
            label10.Text = "收费用量";
            // 
            // tbtotal
            // 
            tbtotal.Location = new Point(564, 288);
            tbtotal.Name = "tbtotal";
            tbtotal.ReadOnly = true;
            tbtotal.Size = new Size(242, 28);
            tbtotal.TabIndex = 4;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(505, 347);
            label11.Name = "label11";
            label11.Size = new Size(42, 21);
            label11.TabIndex = 5;
            label11.Text = "单价";
            // 
            // tbprice
            // 
            tbprice.Location = new Point(564, 346);
            tbprice.Name = "tbprice";
            tbprice.Size = new Size(242, 28);
            tbprice.TabIndex = 4;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(505, 408);
            label12.Name = "label12";
            label12.Size = new Size(42, 21);
            label12.TabIndex = 5;
            label12.Text = "金额";
            // 
            // tbamount
            // 
            tbamount.Location = new Point(564, 407);
            tbamount.Name = "tbamount";
            tbamount.ReadOnly = true;
            tbamount.Size = new Size(242, 28);
            tbamount.TabIndex = 4;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(473, 467);
            label13.Name = "label13";
            label13.Size = new Size(74, 21);
            label13.TabIndex = 5;
            label13.Text = "实收金额";
            // 
            // tbreal
            // 
            tbreal.Location = new Point(564, 466);
            tbreal.Name = "tbreal";
            tbreal.Size = new Size(242, 28);
            tbreal.TabIndex = 4;
            tbreal.TextChanged += tbreal_TextChanged;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(473, 527);
            label14.Name = "label14";
            label14.Size = new Size(74, 21);
            label14.TabIndex = 5;
            label14.Text = "金额大写";
            // 
            // tbrealchn
            // 
            tbrealchn.Location = new Point(564, 526);
            tbrealchn.Name = "tbrealchn";
            tbrealchn.ReadOnly = true;
            tbrealchn.Size = new Size(242, 28);
            tbrealchn.TabIndex = 4;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // Input
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1077, 578);
            Controls.Add(tbnote);
            Controls.Add(label5);
            Controls.Add(tbrealchn);
            Controls.Add(tbreal);
            Controls.Add(tbwastage);
            Controls.Add(label14);
            Controls.Add(tbserial);
            Controls.Add(label13);
            Controls.Add(label9);
            Controls.Add(label4);
            Controls.Add(tbamount);
            Controls.Add(tbconsumption);
            Controls.Add(tbdate);
            Controls.Add(label12);
            Controls.Add(label8);
            Controls.Add(label3);
            Controls.Add(tbprice);
            Controls.Add(tblast);
            Controls.Add(tbname);
            Controls.Add(label11);
            Controls.Add(label7);
            Controls.Add(label2);
            Controls.Add(tbtotal);
            Controls.Add(tbnow);
            Controls.Add(label10);
            Controls.Add(label6);
            Controls.Add(tbcode);
            Controls.Add(label1);
            Controls.Add(BtnClose);
            Controls.Add(BtnPrint);
            Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "Input";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Input";
            TopMost = true;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnPrint;
        private Button BtnClose;
        private Label label1;
        private TextBox tbcode;
        private Label label2;
        private TextBox tbname;
        private Label label3;
        private TextBox tbdate;
        private Label label4;
        private TextBox tbserial;
        private Label label5;
        private TextBox tbnote;
        private Label label6;
        private TextBox tbnow;
        private Label label7;
        private TextBox tblast;
        private Label label8;
        private TextBox tbconsumption;
        private Label label9;
        private TextBox tbwastage;
        private Label label10;
        private TextBox tbtotal;
        private Label label11;
        private TextBox tbprice;
        private Label label12;
        private TextBox tbamount;
        private Label label13;
        private TextBox tbreal;
        private Label label14;
        private TextBox tbrealchn;
        private System.Drawing.Printing.PrintDocument printDocument1;
    }
}