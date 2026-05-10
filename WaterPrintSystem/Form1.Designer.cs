namespace WaterPrintSystem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            录入ToolStripMenuItem = new ToolStripMenuItem();
            月份查询ToolStripMenuItem = new ToolStripMenuItem();
            用户查询ToolStripMenuItem = new ToolStripMenuItem();
            基础信息ToolStripMenuItem = new ToolStripMenuItem();
            关于ToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { 录入ToolStripMenuItem, 月份查询ToolStripMenuItem, 用户查询ToolStripMenuItem, 基础信息ToolStripMenuItem, 关于ToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1395, 25);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // 录入ToolStripMenuItem
            // 
            录入ToolStripMenuItem.Name = "录入ToolStripMenuItem";
            录入ToolStripMenuItem.Size = new Size(44, 21);
            录入ToolStripMenuItem.Text = "录入";
            // 
            // 月份查询ToolStripMenuItem
            // 
            月份查询ToolStripMenuItem.Name = "月份查询ToolStripMenuItem";
            月份查询ToolStripMenuItem.Size = new Size(68, 21);
            月份查询ToolStripMenuItem.Text = "月份查询";
            // 
            // 用户查询ToolStripMenuItem
            // 
            用户查询ToolStripMenuItem.Name = "用户查询ToolStripMenuItem";
            用户查询ToolStripMenuItem.Size = new Size(68, 21);
            用户查询ToolStripMenuItem.Text = "用户查询";
            // 
            // 基础信息ToolStripMenuItem
            // 
            基础信息ToolStripMenuItem.Name = "基础信息ToolStripMenuItem";
            基础信息ToolStripMenuItem.Size = new Size(68, 21);
            基础信息ToolStripMenuItem.Text = "基础信息";
            // 
            // 关于ToolStripMenuItem
            // 
            关于ToolStripMenuItem.Name = "关于ToolStripMenuItem";
            关于ToolStripMenuItem.Size = new Size(44, 21);
            关于ToolStripMenuItem.Text = "关于";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1395, 546);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem 录入ToolStripMenuItem;
        private ToolStripMenuItem 月份查询ToolStripMenuItem;
        private ToolStripMenuItem 用户查询ToolStripMenuItem;
        private ToolStripMenuItem 基础信息ToolStripMenuItem;
        private ToolStripMenuItem 关于ToolStripMenuItem;
    }
}
