namespace WaterPrintSystem
{
    partial class UserForm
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
            textBox1 = new TextBox();
            BtnQuery = new Button();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            BtnOutExcel = new Button();
            label2 = new Label();
            saveFileDialog1 = new SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(236, 43);
            textBox1.Margin = new Padding(4);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "请输入用户编码或用户名";
            textBox1.Size = new Size(201, 28);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // BtnQuery
            // 
            BtnQuery.Location = new Point(464, 43);
            BtnQuery.Name = "BtnQuery";
            BtnQuery.Size = new Size(128, 28);
            BtnQuery.TabIndex = 1;
            BtnQuery.Text = "查询";
            BtnQuery.UseVisualStyleBackColor = true;
            BtnQuery.Click += BtnQuery_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 43);
            label1.Name = "label1";
            label1.Size = new Size(186, 21);
            label1.TabIndex = 2;
            label1.Text = "请输入用户编码或用户名";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(33, 96);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1032, 444);
            dataGridView1.TabIndex = 3;
            dataGridView1.Visible = false;
            // 
            // BtnOutExcel
            // 
            BtnOutExcel.Location = new Point(645, 43);
            BtnOutExcel.Name = "BtnOutExcel";
            BtnOutExcel.Size = new Size(128, 28);
            BtnOutExcel.TabIndex = 1;
            BtnOutExcel.Text = "导出Xls";
            BtnOutExcel.UseVisualStyleBackColor = true;
            BtnOutExcel.Click += BtnOutExcel_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(33, 560);
            label2.Name = "label2";
            label2.Size = new Size(0, 21);
            label2.TabIndex = 4;
            // 
            // saveFileDialog1
            // 
            saveFileDialog1.DefaultExt = "xlsx";
            saveFileDialog1.Filter = "EXCEL2007工作簿|*xlsx";
            saveFileDialog1.Title = "导出为...";
            // 
            // UserForm
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1245, 629);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            Controls.Add(BtnOutExcel);
            Controls.Add(BtnQuery);
            Controls.Add(textBox1);
            Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "UserForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "UserForm";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button BtnQuery;
        private Label label1;
        private DataGridView dataGridView1;
        private Button BtnOutExcel;
        private Label label2;
        private SaveFileDialog saveFileDialog1;
    }
}