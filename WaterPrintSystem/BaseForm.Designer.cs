namespace WaterPrintSystem
{
    partial class BaseForm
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            tbTitle = new TextBox();
            tbCodeLength = new TextBox();
            tbPrice = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label1.Location = new Point(183, 146);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(186, 21);
            label1.TabIndex = 4;
            label1.Text = "请输入城市名或单位名：";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label2.Location = new Point(199, 216);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(170, 21);
            label2.TabIndex = 5;
            label2.Text = "请输入用户编码长度：";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label3.Location = new Point(231, 276);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(138, 21);
            label3.TabIndex = 5;
            label3.Text = "请输入水费单价：";
            // 
            // tbTitle
            // 
            tbTitle.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            tbTitle.Location = new Point(391, 146);
            tbTitle.Margin = new Padding(4);
            tbTitle.Name = "tbTitle";
            tbTitle.Size = new Size(401, 28);
            tbTitle.TabIndex = 0;
            // 
            // tbCodeLength
            // 
            tbCodeLength.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            tbCodeLength.Location = new Point(391, 212);
            tbCodeLength.Margin = new Padding(4);
            tbCodeLength.Name = "tbCodeLength";
            tbCodeLength.PlaceholderText = "9";
            tbCodeLength.Size = new Size(355, 28);
            tbCodeLength.TabIndex = 1;
            tbCodeLength.KeyPress += tbCodeLength_KeyPress;
            // 
            // tbPrice
            // 
            tbPrice.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            tbPrice.Location = new Point(391, 272);
            tbPrice.Margin = new Padding(4);
            tbPrice.Name = "tbPrice";
            tbPrice.PlaceholderText = "2.75";
            tbPrice.Size = new Size(329, 28);
            tbPrice.TabIndex = 2;
            tbPrice.KeyPress += tbPrice_KeyPress;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label4.Location = new Point(213, 172);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(140, 17);
            label4.TabIndex = 4;
            label4.Text = "比如：北京市或宏光小区";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label5.Location = new Point(754, 216);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(26, 21);
            label5.TabIndex = 5;
            label5.Text = "位";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label6.Location = new Point(731, 276);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(49, 21);
            label6.TabIndex = 5;
            label6.Text = "元/吨";
            // 
            // button1
            // 
            button1.Location = new Point(484, 374);
            button1.Name = "button1";
            button1.Size = new Size(75, 35);
            button1.TabIndex = 3;
            button1.Text = "提交";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // BaseForm
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1250, 700);
            Controls.Add(button1);
            Controls.Add(tbPrice);
            Controls.Add(tbCodeLength);
            Controls.Add(tbTitle);
            Controls.Add(label3);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label2);
            Controls.Add(label4);
            Controls.Add(label1);
            Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "BaseForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "BaseForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox tbTitle;
        private TextBox tbCodeLength;
        private TextBox tbPrice;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button button1;
    }
}