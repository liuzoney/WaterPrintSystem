namespace WaterPrintSystem
{
    partial class UserInfoForm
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
            components = new System.ComponentModel.Container();
            BtnAdd = new Button();
            dataGridView1 = new DataGridView();
            tbUserCode = new TextBox();
            label1 = new Label();
            tbUserName = new TextBox();
            label2 = new Label();
            tbLevel = new TextBox();
            label3 = new Label();
            tbTel = new TextBox();
            label4 = new Label();
            tbAddress = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            BtnInXls = new Button();
            BtnOutXls = new Button();
            label10 = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            删除ToolStripMenuItem1 = new ToolStripMenuItem();
            label11 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // BtnAdd
            // 
            BtnAdd.Location = new Point(728, 424);
            BtnAdd.Name = "BtnAdd";
            BtnAdd.Size = new Size(129, 105);
            BtnAdd.TabIndex = 5;
            BtnAdd.Text = "保存";
            BtnAdd.UseVisualStyleBackColor = true;
            BtnAdd.Click += BtnAdd_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(39, 61);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(614, 468);
            dataGridView1.TabIndex = 10;
            dataGridView1.CellMouseDown += dataGridView1_CellMouseDown;
            // 
            // tbUserCode
            // 
            tbUserCode.Location = new Point(761, 54);
            tbUserCode.Name = "tbUserCode";
            tbUserCode.Size = new Size(288, 28);
            tbUserCode.TabIndex = 0;
            tbUserCode.TextChanged += tbUserCode_TextChanged;
            tbUserCode.KeyPress += tbUserCode_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(671, 56);
            label1.Name = "label1";
            label1.Size = new Size(74, 21);
            label1.TabIndex = 8;
            label1.Text = "用户编号";
            // 
            // tbUserName
            // 
            tbUserName.Location = new Point(761, 111);
            tbUserName.Name = "tbUserName";
            tbUserName.Size = new Size(288, 28);
            tbUserName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(671, 113);
            label2.Name = "label2";
            label2.Size = new Size(74, 21);
            label2.TabIndex = 8;
            label2.Text = "用户姓名";
            // 
            // tbLevel
            // 
            tbLevel.Location = new Point(761, 154);
            tbLevel.Name = "tbLevel";
            tbLevel.Size = new Size(288, 28);
            tbLevel.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(671, 156);
            label3.Name = "label3";
            label3.Size = new Size(74, 21);
            label3.TabIndex = 8;
            label3.Text = "用户级别";
            // 
            // tbTel
            // 
            tbTel.Location = new Point(761, 282);
            tbTel.Name = "tbTel";
            tbTel.Size = new Size(288, 28);
            tbTel.TabIndex = 3;
            tbTel.KeyPress += tbTel_KeyPress;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(671, 284);
            label4.Name = "label4";
            label4.Size = new Size(74, 21);
            label4.TabIndex = 8;
            label4.Text = "用户电话";
            // 
            // tbAddress
            // 
            tbAddress.Location = new Point(761, 332);
            tbAddress.Multiline = true;
            tbAddress.Name = "tbAddress";
            tbAddress.Size = new Size(288, 69);
            tbAddress.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(671, 334);
            label5.Name = "label5";
            label5.Size = new Size(74, 21);
            label5.TabIndex = 8;
            label5.Text = "用户地址";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label6.Location = new Point(816, 193);
            label6.Name = "label6";
            label6.Size = new Size(114, 17);
            label6.TabIndex = 9;
            label6.Text = "V1：2个月抄一次表";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label7.Location = new Point(816, 213);
            label7.Name = "label7";
            label7.Size = new Size(114, 17);
            label7.TabIndex = 9;
            label7.Text = "V2：4个月抄一次表";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label8.Location = new Point(816, 233);
            label8.Name = "label8";
            label8.Size = new Size(114, 17);
            label8.TabIndex = 9;
            label8.Text = "V3：6个月抄一次表";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label9.Location = new Point(816, 253);
            label9.Name = "label9";
            label9.Size = new Size(119, 17);
            label9.TabIndex = 9;
            label9.Text = "V4：其他或无人用户";
            // 
            // BtnInXls
            // 
            BtnInXls.Location = new Point(889, 424);
            BtnInXls.Name = "BtnInXls";
            BtnInXls.Size = new Size(159, 44);
            BtnInXls.TabIndex = 6;
            BtnInXls.Text = "导入Excel";
            BtnInXls.UseVisualStyleBackColor = true;
            BtnInXls.Click += BtnInXls_Click;
            // 
            // BtnOutXls
            // 
            BtnOutXls.Location = new Point(889, 485);
            BtnOutXls.Name = "BtnOutXls";
            BtnOutXls.Size = new Size(159, 44);
            BtnOutXls.TabIndex = 7;
            BtnOutXls.Text = "导出Excel";
            BtnOutXls.UseVisualStyleBackColor = true;
            BtnOutXls.Click += BtnOutXls_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label10.Location = new Point(771, 87);
            label10.Name = "label10";
            label10.Size = new Size(80, 17);
            label10.TabIndex = 9;
            label10.Text = "输入用户编码";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { 删除ToolStripMenuItem1 });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(101, 26);
            // 
            // 删除ToolStripMenuItem1
            // 
            删除ToolStripMenuItem1.Name = "删除ToolStripMenuItem1";
            删除ToolStripMenuItem1.Size = new Size(100, 22);
            删除ToolStripMenuItem1.Text = "删除";
            删除ToolStripMenuItem1.Click += 删除ToolStripMenuItem_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(53, 557);
            label11.Name = "label11";
            label11.Size = new Size(64, 21);
            label11.TabIndex = 11;
            label11.Text = "label11";
            // 
            // UserInfoForm
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 621);
            Controls.Add(label11);
            Controls.Add(label5);
            Controls.Add(tbAddress);
            Controls.Add(label4);
            Controls.Add(tbTel);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label10);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(tbLevel);
            Controls.Add(label2);
            Controls.Add(tbUserName);
            Controls.Add(label1);
            Controls.Add(tbUserCode);
            Controls.Add(dataGridView1);
            Controls.Add(BtnOutXls);
            Controls.Add(BtnInXls);
            Controls.Add(BtnAdd);
            Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "UserInfoForm";
            Text = "UserInfoForm";
            Load += UserInfoForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnAdd;
        private DataGridView dataGridView1;
        private TextBox tbUserCode;
        private Label label1;
        private TextBox tbUserName;
        private Label label2;
        private TextBox tbLevel;
        private Label label3;
        private TextBox tbTel;
        private Label label4;
        private TextBox tbAddress;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Button BtnInXls;
        private Button BtnOutXls;
        private Label label10;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem 删除ToolStripMenuItem1;
        private Label label11;
    }
}