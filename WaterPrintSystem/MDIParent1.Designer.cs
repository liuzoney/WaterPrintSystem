namespace WaterPrintSystem
{
    partial class MDIParent1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStrip = new MenuStrip();
            录入ToolStripMenuItem = new ToolStripMenuItem();
            月份查询ToolStripMenuItem = new ToolStripMenuItem();
            用户查询ToolStripMenuItem = new ToolStripMenuItem();
            用户信息ToolStripMenuItem = new ToolStripMenuItem();
            基础信息ToolStripMenuItem = new ToolStripMenuItem();
            关于ToolStripMenuItem = new ToolStripMenuItem();
            statusStrip = new StatusStrip();
            toolStripStatusLabel = new ToolStripStatusLabel();
            toolTip = new ToolTip(components);
            menuStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.Items.AddRange(new ToolStripItem[] { 录入ToolStripMenuItem, 月份查询ToolStripMenuItem, 用户查询ToolStripMenuItem, 用户信息ToolStripMenuItem, 基础信息ToolStripMenuItem, 关于ToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new Padding(7, 3, 0, 3);
            menuStrip.Size = new Size(1084, 27);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "MenuStrip";
            // 
            // 录入ToolStripMenuItem
            // 
            录入ToolStripMenuItem.Name = "录入ToolStripMenuItem";
            录入ToolStripMenuItem.Size = new Size(44, 21);
            录入ToolStripMenuItem.Text = "录入";
            录入ToolStripMenuItem.Click += 录入ToolStripMenuItem_Click;
            // 
            // 月份查询ToolStripMenuItem
            // 
            月份查询ToolStripMenuItem.Name = "月份查询ToolStripMenuItem";
            月份查询ToolStripMenuItem.Size = new Size(68, 21);
            月份查询ToolStripMenuItem.Text = "单据查询";
            月份查询ToolStripMenuItem.Click += 月份查询ToolStripMenuItem_Click;
            // 
            // 用户查询ToolStripMenuItem
            // 
            用户查询ToolStripMenuItem.Name = "用户查询ToolStripMenuItem";
            用户查询ToolStripMenuItem.Size = new Size(68, 21);
            用户查询ToolStripMenuItem.Text = "用户查询";
            用户查询ToolStripMenuItem.Click += 用户查询ToolStripMenuItem_Click;
            // 
            // 用户信息ToolStripMenuItem
            // 
            用户信息ToolStripMenuItem.Name = "用户信息ToolStripMenuItem";
            用户信息ToolStripMenuItem.Size = new Size(68, 21);
            用户信息ToolStripMenuItem.Text = "用户信息";
            用户信息ToolStripMenuItem.Click += 用户信息ToolStripMenuItem_Click;
            // 
            // 基础信息ToolStripMenuItem
            // 
            基础信息ToolStripMenuItem.Name = "基础信息ToolStripMenuItem";
            基础信息ToolStripMenuItem.Size = new Size(68, 21);
            基础信息ToolStripMenuItem.Text = "基础信息";
            基础信息ToolStripMenuItem.Click += 基础信息ToolStripMenuItem_Click;
            // 
            // 关于ToolStripMenuItem
            // 
            关于ToolStripMenuItem.Name = "关于ToolStripMenuItem";
            关于ToolStripMenuItem.Size = new Size(44, 21);
            关于ToolStripMenuItem.Text = "关于";
            关于ToolStripMenuItem.Click += 关于ToolStripMenuItem_Click;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel });
            statusStrip.Location = new Point(0, 639);
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new Padding(1, 0, 16, 0);
            statusStrip.Size = new Size(1084, 22);
            statusStrip.TabIndex = 2;
            statusStrip.Text = "StatusStrip";
            // 
            // toolStripStatusLabel
            // 
            toolStripStatusLabel.Name = "toolStripStatusLabel";
            toolStripStatusLabel.Size = new Size(32, 17);
            toolStripStatusLabel.Text = "状态";
            // 
            // MDIParent1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 661);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            IsMdiContainer = true;
            MainMenuStrip = menuStrip;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "MDIParent1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MDIParent1";
            TopMost = true;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }
        #endregion


        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.ToolTip toolTip;
        private ToolStripMenuItem 录入ToolStripMenuItem;
        private ToolStripMenuItem 月份查询ToolStripMenuItem;
        private ToolStripMenuItem 用户查询ToolStripMenuItem;
        private ToolStripMenuItem 基础信息ToolStripMenuItem;
        private ToolStripMenuItem 关于ToolStripMenuItem;
        private ToolStripMenuItem 用户信息ToolStripMenuItem;
    }
}



